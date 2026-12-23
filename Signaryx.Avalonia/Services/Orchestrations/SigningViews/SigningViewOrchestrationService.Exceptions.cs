// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Avalonia.Models.Services.Foundations.DocumentPages.Exceptions;
using Signaryx.Avalonia.Models.Services.Foundations.Signings.Exceptions;
using Signaryx.Avalonia.Models.Services.Orchestrations.SigningViews.Exceptions;
using Xeptions;

namespace Signaryx.Avalonia.Services.Orchestrations.SigningViews
{
    internal partial class SigningViewOrchestrationService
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
            catch (SigningValidationException signingValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    signingValidationException.InnerException as Xeption);
            }
            catch (SigningDependencyValidationException signingDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    signingDependencyValidationException.InnerException as Xeption);
            }
            catch (DocumentPageValidationException documentPageValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    documentPageValidationException.InnerException as Xeption);
            }
            catch (DocumentPageDependencyValidationException documentPageDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    documentPageDependencyValidationException.InnerException as Xeption);
            }
            catch (SigningDependencyException signingDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    signingDependencyException.InnerException as Xeption);
            }
            catch (SigningServiceException signingServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    signingServiceException.InnerException as Xeption);
            }
            catch (DocumentPageServiceException documentPageServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    documentPageServiceException.InnerException as Xeption);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                var failedSigningViewOrchestrationServiceException =
                    new FailedSigningViewOrchestrationServiceException(
                        message: "Failed signing view orchestration service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(
                    failedSigningViewOrchestrationServiceException);
            }
        }

        private async ValueTask<SigningViewOrchestrationDependencyValidationException> CreateAndLogDependencyValidationExceptionAsync(
            Xeption exception)
        {
            var signingViewOrchestrationDependencyValidationException =
                new SigningViewOrchestrationDependencyValidationException(
                    message: "Signing view orchestration dependency validation error occurred, " +
                            "fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingViewOrchestrationDependencyValidationException);

            return signingViewOrchestrationDependencyValidationException;
        }

        private async ValueTask<SigningViewOrchestrationDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var signingViewOrchestrationDependencyException =
                new SigningViewOrchestrationDependencyException(
                    message: "Signing view orchestration dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingViewOrchestrationDependencyException);

            return signingViewOrchestrationDependencyException;
        }

        private async ValueTask<SigningViewOrchestrationServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var signingViewOrchestrationServiceException =
                new SigningViewOrchestrationServiceException(
                    message: "Signing view orchestration service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingViewOrchestrationServiceException);

            return signingViewOrchestrationServiceException;
        }
    }
}
