// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Clients.Documents.Exceptions;
using Signaryx.Core.Models.Clients.ProviderSignings.Exceptions;
using Signaryx.Core.Models.Clients.SigningSessions.Exceptions;
using Signaryx.Samples.Blazor.Models.Views.AgreementViews.Exceptions;
using Xeptions;

namespace Signaryx.Samples.Blazor.Services.Views.AgreementViews
{
    public partial class AgreementViewService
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
            catch (InvalidAgreementViewException invalidAgreementViewException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidAgreementViewException);
            }
            catch (DocumentClientValidationException documentClientValidationException)
            {
                throw await CreateAndLogValidationExceptionAsync(
                    documentClientValidationException.InnerException as Xeption);
            }
            catch (SigningSessionClientValidationException signingSessionClientValidationException)
            {
                throw await CreateAndLogValidationExceptionAsync(
                    signingSessionClientValidationException.InnerException as Xeption);
            }
            catch (ProviderSigningClientValidationException providerSigningClientValidationException)
            {
                throw await CreateAndLogValidationExceptionAsync(
                    providerSigningClientValidationException.InnerException as Xeption);
            }
            catch (DocumentClientDependencyException documentClientDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    documentClientDependencyException.InnerException as Xeption);
            }
            catch (DocumentClientServiceException documentClientServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    documentClientServiceException.InnerException as Xeption);
            }
            catch (SigningSessionClientDependencyException signingSessionClientDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    signingSessionClientDependencyException.InnerException as Xeption);
            }
            catch (SigningSessionClientServiceException signingSessionClientServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    signingSessionClientServiceException.InnerException as Xeption);
            }
            catch (ProviderSigningClientDependencyException providerSigningClientDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    providerSigningClientDependencyException.InnerException as Xeption);
            }
            catch (ProviderSigningClientServiceException providerSigningClientServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    providerSigningClientServiceException.InnerException as Xeption);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                var failedAgreementViewServiceException =
                    new FailedAgreementViewServiceException(
                        message: "Failed agreement view service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedAgreementViewServiceException);
            }
        }

        private async ValueTask<AgreementViewValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var agreementViewValidationException =
                new AgreementViewValidationException(
                    message: "Agreement view validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(agreementViewValidationException);

            return agreementViewValidationException;
        }

        private async ValueTask<AgreementViewDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var agreementViewDependencyException =
                new AgreementViewDependencyException(
                    message: "Agreement view dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(agreementViewDependencyException);

            return agreementViewDependencyException;
        }

        private async ValueTask<AgreementViewServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var agreementViewServiceException =
                new AgreementViewServiceException(
                    message: "Agreement view service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(agreementViewServiceException);

            return agreementViewServiceException;
        }
    }
}
