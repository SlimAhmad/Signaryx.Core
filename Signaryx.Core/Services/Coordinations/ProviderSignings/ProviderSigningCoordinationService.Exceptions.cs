// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Coordinations.ProviderSignings.Exceptions;
using Signaryx.Core.Models.Services.Orchestrations.Documents.Exceptions;
using Signaryx.Core.Models.Services.Orchestrations.ProviderRequests.Exceptions;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Coordinations.ProviderSignings
{
    internal partial class ProviderSigningCoordinationService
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
            catch (NullProviderSigningCoordinationException nullProviderSigningCoordinationException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullProviderSigningCoordinationException);
            }
            catch (InvalidProviderSigningCoordinationException invalidProviderSigningCoordinationException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidProviderSigningCoordinationException);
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
            catch (ProviderRequestOrchestrationValidationException providerRequestOrchestrationValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    providerRequestOrchestrationValidationException);
            }
            catch (
                ProviderRequestOrchestrationDependencyValidationException providerRequestOrchestrationDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    providerRequestOrchestrationDependencyValidationException);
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
            catch (ProviderRequestOrchestrationDependencyException providerRequestOrchestrationDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(providerRequestOrchestrationDependencyException);
            }
            catch (ProviderRequestOrchestrationServiceException providerRequestOrchestrationServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(providerRequestOrchestrationServiceException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception serviceException)
            {
                var failedProviderSigningCoordinationServiceException =
                    new FailedProviderSigningCoordinationServiceException(
                        message: "Failed provider signing coordination service error occurred, contact support.",
                        innerException: serviceException,
                        data: serviceException.Data);

                throw await CreateAndLogServiceExceptionAsync(
                    failedProviderSigningCoordinationServiceException);
            }
        }

        private async ValueTask<ProviderSigningCoordinationValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var providerSigningCoordinationValidationException =
                new ProviderSigningCoordinationValidationException(
                    message: "Provider signing coordination validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(providerSigningCoordinationValidationException);

            return providerSigningCoordinationValidationException;
        }

        private async ValueTask<ProviderSigningCoordinationDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var providerSigningCoordinationDependencyValidationException =
                new ProviderSigningCoordinationDependencyValidationException(
                    message: "Provider signing coordination dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: exception.InnerException as Xeption);

            await this.loggingBroker.LogErrorAsync(providerSigningCoordinationDependencyValidationException);

            return providerSigningCoordinationDependencyValidationException;
        }

        private async ValueTask<ProviderSigningCoordinationDependencyException>
            CreateAndLogDependencyExceptionAsync(Xeption exception)
        {
            var providerSigningCoordinationDependencyException =
                new ProviderSigningCoordinationDependencyException(
                    message: "Provider signing coordination dependency error occurred, contact support.",
                    innerException: exception.InnerException as Xeption);

            await this.loggingBroker.LogErrorAsync(providerSigningCoordinationDependencyException);

            return providerSigningCoordinationDependencyException;
        }

        private async ValueTask<ProviderSigningCoordinationServiceException>
            CreateAndLogServiceExceptionAsync(Xeption exception)
        {
            var providerSigningCoordinationServiceException =
                new ProviderSigningCoordinationServiceException(
                    message: "Provider signing coordination service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(providerSigningCoordinationServiceException);

            return providerSigningCoordinationServiceException;
        }
    }
}
