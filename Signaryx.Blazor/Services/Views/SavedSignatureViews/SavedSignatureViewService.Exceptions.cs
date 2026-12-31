// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Blazor.Models.Views.SavedSignatureViews.Exceptions;
using Signaryx.Core.Models.Clients.SignatureIdentities.Exceptions;
using Xeptions;

namespace Signaryx.Blazor.Services.Views.SavedSignatureViews
{
    internal partial class SavedSignatureViewService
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
            catch (InvalidSavedSignatureViewException invalidSavedSignatureViewException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidSavedSignatureViewException);
            }
            catch (SignatureIdentityClientValidationException signatureIdentityClientValidationException)
            {
                throw await CreateAndLogValidationExceptionAsync(
                    signatureIdentityClientValidationException.InnerException as Xeption);
            }
            catch (SignatureIdentityClientDependencyException signatureIdentityClientDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    signatureIdentityClientDependencyException.InnerException as Xeption);
            }
            catch (SignatureIdentityClientServiceException signatureIdentityClientServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    signatureIdentityClientServiceException.InnerException as Xeption);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                var failedSavedSignatureViewServiceException =
                    new FailedSavedSignatureViewServiceException(
                        message: "Failed saved signature view service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedSavedSignatureViewServiceException);
            }
        }

        private async ValueTask<SavedSignatureViewValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var savedSignatureViewValidationException =
                new SavedSignatureViewValidationException(
                    message: "Saved signature view validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(savedSignatureViewValidationException);

            return savedSignatureViewValidationException;
        }

        private async ValueTask<SavedSignatureViewDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var savedSignatureViewDependencyException =
                new SavedSignatureViewDependencyException(
                    message: "Saved signature view dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(savedSignatureViewDependencyException);

            return savedSignatureViewDependencyException;
        }

        private async ValueTask<SavedSignatureViewServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var savedSignatureViewServiceException =
                new SavedSignatureViewServiceException(
                    message: "Saved signature view service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(savedSignatureViewServiceException);

            return savedSignatureViewServiceException;
        }
    }
}
