// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Blazor.Models.Views.TrackingViews.Exceptions;
using Signaryx.Core.Models.Clients.Documents.Exceptions;
using Signaryx.Core.Models.Clients.ProviderSignings.Exceptions;
using Signaryx.Core.Models.Clients.SigningReminders.Exceptions;
using Signaryx.Core.Models.Clients.SigningSessions.Exceptions;
using Xeptions;

namespace Signaryx.Blazor.Services.Views.TrackingViews
{
    internal partial class TrackingViewService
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
            catch (InvalidTrackingViewException invalidTrackingViewException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidTrackingViewException);
            }
            catch (SigningSessionClientValidationException signingSessionClientValidationException)
            {
                throw await CreateAndLogValidationExceptionAsync(
                    signingSessionClientValidationException.InnerException as Xeption);
            }
            catch (SigningReminderClientValidationException signingReminderClientValidationException)
            {
                throw await CreateAndLogValidationExceptionAsync(
                    signingReminderClientValidationException.InnerException as Xeption);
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
            catch (SigningReminderClientDependencyException signingReminderClientDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    signingReminderClientDependencyException.InnerException as Xeption);
            }
            catch (SigningReminderClientServiceException signingReminderClientServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    signingReminderClientServiceException.InnerException as Xeption);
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
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                var failedTrackingViewServiceException =
                    new FailedTrackingViewServiceException(
                        message: "Failed tracking view service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedTrackingViewServiceException);
            }
        }

        private async ValueTask<TrackingViewValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var trackingViewValidationException =
                new TrackingViewValidationException(
                    message: "Tracking view validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(trackingViewValidationException);

            return trackingViewValidationException;
        }

        private async ValueTask<TrackingViewDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var trackingViewDependencyException =
                new TrackingViewDependencyException(
                    message: "Tracking view dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(trackingViewDependencyException);

            return trackingViewDependencyException;
        }

        private async ValueTask<TrackingViewServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var trackingViewServiceException =
                new TrackingViewServiceException(
                    message: "Tracking view service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(trackingViewServiceException);

            return trackingViewServiceException;
        }
    }
}
