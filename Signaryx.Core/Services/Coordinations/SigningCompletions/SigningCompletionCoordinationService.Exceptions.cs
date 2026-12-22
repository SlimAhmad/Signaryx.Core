// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Coordinations.SigningCompletions.Exceptions;
using Signaryx.Core.Models.Services.Orchestrations.Documents.Exceptions;
using Signaryx.Core.Models.Services.Orchestrations.SignatureFields.Exceptions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Coordinations.SigningCompletions
{
    internal partial class SigningCompletionCoordinationService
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
            catch (InvalidSigningCompletionCoordinationException invalidSigningCompletionCoordinationException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidSigningCompletionCoordinationException);
            }
            catch (DocumentOrchestrationValidationException documentOrchestrationValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(documentOrchestrationValidationException);
            }
            catch (
                DocumentOrchestrationDependencyValidationException documentOrchestrationDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    documentOrchestrationDependencyValidationException);
            }
            catch (SigningSessionOrchestrationValidationException signingSessionOrchestrationValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    signingSessionOrchestrationValidationException);
            }
            catch (
                SigningSessionOrchestrationDependencyValidationException signingSessionOrchestrationDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    signingSessionOrchestrationDependencyValidationException);
            }
            catch (SignatureFieldOrchestrationValidationException signatureFieldOrchestrationValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    signatureFieldOrchestrationValidationException);
            }
            catch (
                SignatureFieldOrchestrationDependencyValidationException signatureFieldOrchestrationDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    signatureFieldOrchestrationDependencyValidationException);
            }
            catch (DocumentOrchestrationDependencyException documentOrchestrationDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(documentOrchestrationDependencyException);
            }
            catch (DocumentOrchestrationServiceException documentOrchestrationServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(documentOrchestrationServiceException);
            }
            catch (SigningSessionOrchestrationDependencyException signingSessionOrchestrationDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(signingSessionOrchestrationDependencyException);
            }
            catch (SigningSessionOrchestrationServiceException signingSessionOrchestrationServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(signingSessionOrchestrationServiceException);
            }
            catch (SignatureFieldOrchestrationDependencyException signatureFieldOrchestrationDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(signatureFieldOrchestrationDependencyException);
            }
            catch (SignatureFieldOrchestrationServiceException signatureFieldOrchestrationServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(signatureFieldOrchestrationServiceException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception serviceException)
            {
                var failedSigningCompletionCoordinationServiceException =
                    new FailedSigningCompletionCoordinationServiceException(
                        message: "Failed signing completion coordination service error occurred, contact support.",
                        innerException: serviceException,
                        data: serviceException.Data);

                throw await CreateAndLogServiceExceptionAsync(
                    failedSigningCompletionCoordinationServiceException);
            }
        }

        private async ValueTask<SigningCompletionCoordinationValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var signingCompletionCoordinationValidationException =
                new SigningCompletionCoordinationValidationException(
                    message: "Signing completion coordination validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingCompletionCoordinationValidationException);

            return signingCompletionCoordinationValidationException;
        }

        private async ValueTask<SigningCompletionCoordinationDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var signingCompletionCoordinationDependencyValidationException =
                new SigningCompletionCoordinationDependencyValidationException(
                    message: "Signing completion coordination dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: exception.InnerException as Xeption);

            await this.loggingBroker.LogErrorAsync(signingCompletionCoordinationDependencyValidationException);

            return signingCompletionCoordinationDependencyValidationException;
        }

        private async ValueTask<SigningCompletionCoordinationDependencyException>
            CreateAndLogDependencyExceptionAsync(Xeption exception)
        {
            var signingCompletionCoordinationDependencyException =
                new SigningCompletionCoordinationDependencyException(
                    message: "Signing completion coordination dependency error occurred, contact support.",
                    innerException: exception.InnerException as Xeption);

            await this.loggingBroker.LogErrorAsync(signingCompletionCoordinationDependencyException);

            return signingCompletionCoordinationDependencyException;
        }

        private async ValueTask<SigningCompletionCoordinationServiceException>
            CreateAndLogServiceExceptionAsync(Xeption exception)
        {
            var signingCompletionCoordinationServiceException =
                new SigningCompletionCoordinationServiceException(
                    message: "Signing completion coordination service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingCompletionCoordinationServiceException);

            return signingCompletionCoordinationServiceException;
        }
    }
}
