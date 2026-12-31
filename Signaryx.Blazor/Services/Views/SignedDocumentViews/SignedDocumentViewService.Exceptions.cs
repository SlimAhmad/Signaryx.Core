// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Blazor.Models.Views.SignedDocumentViews.Exceptions;
using Signaryx.Core.Models.Clients.Documents.Exceptions;
using Signaryx.Core.Models.Clients.ProviderSignings.Exceptions;
using Signaryx.Core.Models.Clients.SignedDocuments.Exceptions;
using Signaryx.Core.Models.Clients.SigningSessions.Exceptions;
using Xeptions;

namespace Signaryx.Blazor.Services.Views.SignedDocumentViews
{
    internal partial class SignedDocumentViewService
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
            catch (InvalidSignedDocumentViewException invalidSignedDocumentViewException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidSignedDocumentViewException);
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
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                var failedSignedDocumentViewServiceException =
                    new FailedSignedDocumentViewServiceException(
                        message: "Failed signed document view service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedSignedDocumentViewServiceException);
            }
        }

        private async ValueTask<SignedDocumentViewValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var signedDocumentViewValidationException =
                new SignedDocumentViewValidationException(
                    message: "Signed document view validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signedDocumentViewValidationException);

            return signedDocumentViewValidationException;
        }

        private async ValueTask<SignedDocumentViewDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var signedDocumentViewDependencyException =
                new SignedDocumentViewDependencyException(
                    message: "Signed document view dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signedDocumentViewDependencyException);

            return signedDocumentViewDependencyException;
        }

        private async ValueTask<SignedDocumentViewServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var signedDocumentViewServiceException =
                new SignedDocumentViewServiceException(
                    message: "Signed document view service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signedDocumentViewServiceException);

            return signedDocumentViewServiceException;
        }
    }
}
