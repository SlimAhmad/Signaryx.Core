// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Coordinations.ProviderSignings.Exceptions;
using Signaryx.Core.Models.Services.Coordinations.SigningRequests.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Managements.SigningInvitations.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Managements.SigningInvitations
{
    internal partial class SigningInvitationManagementService
    {
        private delegate ValueTask<SigningSession> ReturningSigningSessionFunction();

        private async ValueTask<SigningSession> TryCatch(
            ReturningSigningSessionFunction returningSigningSessionFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningSigningSessionFunction();
            }
            catch (NullSigningInvitationManagementException nullSigningInvitationManagementException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullSigningInvitationManagementException);
            }
            catch (InvalidSigningInvitationManagementException invalidSigningInvitationManagementException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidSigningInvitationManagementException);
            }
            catch (SigningRequestCoordinationValidationException signingRequestCoordinationValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    signingRequestCoordinationValidationException);
            }
            catch (
                SigningRequestCoordinationDependencyValidationException
                    signingRequestCoordinationDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    signingRequestCoordinationDependencyValidationException);
            }
            catch (ProviderSigningCoordinationValidationException providerSigningCoordinationValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    providerSigningCoordinationValidationException);
            }
            catch (
                ProviderSigningCoordinationDependencyValidationException
                    providerSigningCoordinationDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    providerSigningCoordinationDependencyValidationException);
            }
            catch (SigningRequestCoordinationDependencyException signingRequestCoordinationDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(signingRequestCoordinationDependencyException);
            }
            catch (SigningRequestCoordinationServiceException signingRequestCoordinationServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(signingRequestCoordinationServiceException);
            }
            catch (ProviderSigningCoordinationDependencyException providerSigningCoordinationDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(providerSigningCoordinationDependencyException);
            }
            catch (ProviderSigningCoordinationServiceException providerSigningCoordinationServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(providerSigningCoordinationServiceException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception serviceException)
            {
                var failedSigningInvitationManagementServiceException =
                    new FailedSigningInvitationManagementServiceException(
                        message: "Failed signing invitation management service error occurred, contact support.",
                        innerException: serviceException,
                        data: serviceException.Data);

                throw await CreateAndLogServiceExceptionAsync(
                    failedSigningInvitationManagementServiceException);
            }
        }

        private async ValueTask<SigningInvitationManagementValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var signingInvitationManagementValidationException =
                new SigningInvitationManagementValidationException(
                    message: "Signing invitation management validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingInvitationManagementValidationException);

            return signingInvitationManagementValidationException;
        }

        private async ValueTask<SigningInvitationManagementDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var signingInvitationManagementDependencyValidationException =
                new SigningInvitationManagementDependencyValidationException(
                    message: "Signing invitation management dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: exception.InnerException as Xeption);

            await this.loggingBroker.LogErrorAsync(signingInvitationManagementDependencyValidationException);

            return signingInvitationManagementDependencyValidationException;
        }

        private async ValueTask<SigningInvitationManagementDependencyException>
            CreateAndLogDependencyExceptionAsync(Xeption exception)
        {
            var signingInvitationManagementDependencyException =
                new SigningInvitationManagementDependencyException(
                    message: "Signing invitation management dependency error occurred, contact support.",
                    innerException: exception.InnerException as Xeption);

            await this.loggingBroker.LogErrorAsync(signingInvitationManagementDependencyException);

            return signingInvitationManagementDependencyException;
        }

        private async ValueTask<SigningInvitationManagementServiceException>
            CreateAndLogServiceExceptionAsync(Xeption exception)
        {
            var signingInvitationManagementServiceException =
                new SigningInvitationManagementServiceException(
                    message: "Signing invitation management service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signingInvitationManagementServiceException);

            return signingInvitationManagementServiceException;
        }
    }
}
