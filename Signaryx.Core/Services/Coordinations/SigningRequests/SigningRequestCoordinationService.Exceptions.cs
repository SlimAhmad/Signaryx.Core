// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Coordinations.SigningRequests.Exceptions;
using Signaryx.Core.Models.Services.Orchestrations.Documents.Exceptions;
using Signaryx.Core.Models.Services.Orchestrations.SignatureFields.Exceptions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Coordinations.SigningRequests
{
    internal partial class SigningRequestCoordinationService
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
            catch (NullSigningRequestCoordinationException nullSigningRequestCoordinationException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullSigningRequestCoordinationException);
            }
            catch (InvalidSigningRequestCoordinationException invalidSigningRequestCoordinationException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidSigningRequestCoordinationException);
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
                SigningSessionOrchestrationDependencyValidationException
                    signingSessionOrchestrationDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    signingSessionOrchestrationDependencyValidationException);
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
                var failedSigningRequestCoordinationServiceException =
                    new FailedSigningRequestCoordinationServiceException(
                        message: "Failed signing request coordination service error occurred, contact support.",
                        innerException: serviceException,
                        data: serviceException.Data);

                throw await CreateAndLogServiceExceptionAsync(
                    failedSigningRequestCoordinationServiceException);
            }
        }

        private async ValueTask<SigningRequestCoordinationValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var signingRequestCoordinationValidationException =
                new SigningRequestCoordinationValidationException(
                    message: "Signing request coordination validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingRequestCoordinationValidationException);

            return signingRequestCoordinationValidationException;
        }

        private async ValueTask<SigningRequestCoordinationDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var signingRequestCoordinationDependencyValidationException =
                new SigningRequestCoordinationDependencyValidationException(
                    message: "Signing request coordination dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: exception.InnerException as Xeption);

            await this.loggingBroker.LogErrorAsync(signingRequestCoordinationDependencyValidationException);

            return signingRequestCoordinationDependencyValidationException;
        }

        private async ValueTask<SigningRequestCoordinationDependencyException>
            CreateAndLogDependencyExceptionAsync(Xeption exception)
        {
            var signingRequestCoordinationDependencyException =
                new SigningRequestCoordinationDependencyException(
                    message: "Signing request coordination dependency error occurred, contact support.",
                    innerException: exception.InnerException as Xeption);

            await this.loggingBroker.LogErrorAsync(signingRequestCoordinationDependencyException);

            return signingRequestCoordinationDependencyException;
        }

        private async ValueTask<SigningRequestCoordinationServiceException>
            CreateAndLogServiceExceptionAsync(Xeption exception)
        {
            var signingRequestCoordinationServiceException =
                new SigningRequestCoordinationServiceException(
                    message: "Signing request coordination service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingRequestCoordinationServiceException);

            return signingRequestCoordinationServiceException;
        }
    }
}
