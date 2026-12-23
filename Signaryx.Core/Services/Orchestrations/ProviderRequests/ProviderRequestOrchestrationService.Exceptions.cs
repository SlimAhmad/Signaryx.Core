// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.ProviderRequests.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SignatureFields.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SigningRequests.Exceptions;
using Signaryx.Core.Models.Services.Orchestrations.ProviderRequests.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Orchestrations.ProviderRequests
{
    internal partial class ProviderRequestOrchestrationService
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
            catch (NullProviderRequestOrchestrationException nullProviderRequestOrchestrationException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullProviderRequestOrchestrationException);
            }
            catch (InvalidProviderRequestOrchestrationException invalidProviderRequestOrchestrationException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidProviderRequestOrchestrationException);
            }
            catch (ProviderRequestValidationException providerRequestValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(providerRequestValidationException);
            }
            catch (ProviderRequestDependencyValidationException providerRequestDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    providerRequestDependencyValidationException);
            }
            catch (SignatureFieldValidationException signatureFieldValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(signatureFieldValidationException);
            }
            catch (SignatureFieldDependencyValidationException signatureFieldDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(signatureFieldDependencyValidationException);
            }
            catch (SigningRequestValidationException signingRequestValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(signingRequestValidationException);
            }
            catch (SigningRequestDependencyValidationException signingRequestDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(signingRequestDependencyValidationException);
            }
            catch (ProviderRequestDependencyException providerRequestDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(providerRequestDependencyException);
            }
            catch (ProviderRequestServiceException providerRequestServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(providerRequestServiceException);
            }
            catch (SignatureFieldDependencyException signatureFieldDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(signatureFieldDependencyException);
            }
            catch (SignatureFieldServiceException signatureFieldServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(signatureFieldServiceException);
            }
            catch (SigningRequestDependencyException signingRequestDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(signingRequestDependencyException);
            }
            catch (SigningRequestServiceException signingRequestServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(signingRequestServiceException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception serviceException)
            {
                var failedProviderRequestOrchestrationServiceException =
                    new FailedProviderRequestOrchestrationServiceException(
                        message: "Failed provider request orchestration service error occurred, contact support.",
                        innerException: serviceException,
                        data: serviceException.Data);

                throw await CreateAndLogServiceExceptionAsync(
                    failedProviderRequestOrchestrationServiceException);
            }
        }

        private async ValueTask<ProviderRequestOrchestrationValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var providerRequestOrchestrationValidationException =
                new ProviderRequestOrchestrationValidationException(
                    message: "Provider request orchestration validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(providerRequestOrchestrationValidationException);

            return providerRequestOrchestrationValidationException;
        }

        private async ValueTask<ProviderRequestOrchestrationDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var providerRequestOrchestrationDependencyValidationException =
                new ProviderRequestOrchestrationDependencyValidationException(
                    message: "Provider request orchestration dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: exception.InnerException as Xeption);

            await this.loggingBroker.LogErrorAsync(providerRequestOrchestrationDependencyValidationException);

            return providerRequestOrchestrationDependencyValidationException;
        }

        private async ValueTask<ProviderRequestOrchestrationDependencyException>
            CreateAndLogDependencyExceptionAsync(Xeption exception)
        {
            var providerRequestOrchestrationDependencyException =
                new ProviderRequestOrchestrationDependencyException(
                    message: "Provider request orchestration dependency error occurred, contact support.",
                    innerException: exception.InnerException as Xeption);

            await this.loggingBroker.LogErrorAsync(providerRequestOrchestrationDependencyException);

            return providerRequestOrchestrationDependencyException;
        }

        private async ValueTask<ProviderRequestOrchestrationServiceException>
            CreateAndLogServiceExceptionAsync(Xeption exception)
        {
            var providerRequestOrchestrationServiceException =
                new ProviderRequestOrchestrationServiceException(
                    message: "Provider request orchestration service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(providerRequestOrchestrationServiceException);

            return providerRequestOrchestrationServiceException;
        }
    }
}
