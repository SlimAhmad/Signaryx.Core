// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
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
