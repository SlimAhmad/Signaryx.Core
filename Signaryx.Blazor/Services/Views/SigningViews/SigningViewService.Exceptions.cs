// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Blazor.Models.Views.SigningViews.Exceptions;
using Signaryx.Core.Models.Clients.Documents.Exceptions;
using Signaryx.Core.Models.Clients.ProviderSignings.Exceptions;
using Signaryx.Core.Models.Clients.SignedDocuments.Exceptions;
using Signaryx.Core.Models.Clients.SigningCodes.Exceptions;
using Signaryx.Core.Models.Clients.SigningSessions.Exceptions;
using Xeptions;

namespace Signaryx.Blazor.Services.Views.SigningViews
{
    internal partial class SigningViewService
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
            catch (InvalidSigningViewException invalidSigningViewException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidSigningViewException);
            }
            catch (SigningSessionClientValidationException signingSessionClientValidationException)
            {
                throw await CreateAndLogValidationExceptionAsync(
                    signingSessionClientValidationException.InnerException as Xeption);
            }
            catch (SigningCodeClientValidationException signingCodeClientValidationException)
            {
                throw await CreateAndLogValidationExceptionAsync(
                    signingCodeClientValidationException.InnerException as Xeption);
            }
            catch (DocumentClientValidationException documentClientValidationException)
            {
                throw await CreateAndLogValidationExceptionAsync(
                    documentClientValidationException.InnerException as Xeption);
            }
            catch (SignedDocumentClientValidationException signedDocumentClientValidationException)
            {
                throw await CreateAndLogValidationExceptionAsync(
                    signedDocumentClientValidationException.InnerException as Xeption);
            }
            catch (ProviderSigningClientValidationException providerSigningClientValidationException)
            {
                throw await CreateAndLogValidationExceptionAsync(
                    providerSigningClientValidationException.InnerException as Xeption);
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
            catch (SigningCodeClientDependencyException signingCodeClientDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    signingCodeClientDependencyException.InnerException as Xeption);
            }
            catch (SigningCodeClientServiceException signingCodeClientServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    signingCodeClientServiceException.InnerException as Xeption);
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
            catch (SignedDocumentClientDependencyException signedDocumentClientDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    signedDocumentClientDependencyException.InnerException as Xeption);
            }
            catch (SignedDocumentClientServiceException signedDocumentClientServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    signedDocumentClientServiceException.InnerException as Xeption);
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
                var failedSigningViewServiceException =
                    new FailedSigningViewServiceException(
                        message: "Failed signing view service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedSigningViewServiceException);
            }
        }

        private async ValueTask<SigningViewValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var signingViewValidationException =
                new SigningViewValidationException(
                    message: "Signing view validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingViewValidationException);

            return signingViewValidationException;
        }

        private async ValueTask<SigningViewDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var signingViewDependencyException =
                new SigningViewDependencyException(
                    message: "Signing view dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingViewDependencyException);

            return signingViewDependencyException;
        }

        private async ValueTask<SigningViewServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var signingViewServiceException =
                new SigningViewServiceException(
                    message: "Signing view service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingViewServiceException);

            return signingViewServiceException;
        }
    }
}
