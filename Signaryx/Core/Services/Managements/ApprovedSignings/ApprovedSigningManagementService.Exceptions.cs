// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Coordinations.Approvals.Exceptions;
using Signaryx.Core.Models.Services.Coordinations.ProviderSignings.Exceptions;
using Signaryx.Core.Models.Services.Coordinations.SigningRequests.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SigningSessions;
using Signaryx.Core.Models.Services.Managements.ApprovedSignings.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Managements.ApprovedSignings
{
    internal partial class ApprovedSigningManagementService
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
            catch (NullApprovedSigningManagementException nullApprovedSigningManagementException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullApprovedSigningManagementException);
            }
            catch (InvalidApprovedSigningManagementException invalidApprovedSigningManagementException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidApprovedSigningManagementException);
            }
            catch (ApprovalCoordinationValidationException approvalCoordinationValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(approvalCoordinationValidationException);
            }
            catch (ApprovalCoordinationDependencyValidationException approvalCoordinationDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(
                    approvalCoordinationDependencyValidationException);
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
            catch (ApprovalCoordinationDependencyException approvalCoordinationDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(approvalCoordinationDependencyException);
            }
            catch (ApprovalCoordinationServiceException approvalCoordinationServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(approvalCoordinationServiceException);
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
                var failedApprovedSigningManagementServiceException =
                    new FailedApprovedSigningManagementServiceException(
                        message: "Failed approved signing management service error occurred, contact support.",
                        innerException: serviceException,
                        data: serviceException.Data);

                throw await CreateAndLogServiceExceptionAsync(
                    failedApprovedSigningManagementServiceException);
            }
        }

        private async ValueTask<ApprovedSigningManagementValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var approvedSigningManagementValidationException =
                new ApprovedSigningManagementValidationException(
                    message: "Approved signing management validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(approvedSigningManagementValidationException);

            return approvedSigningManagementValidationException;
        }

        private async ValueTask<ApprovedSigningManagementDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var approvedSigningManagementDependencyValidationException =
                new ApprovedSigningManagementDependencyValidationException(
                    message: "Approved signing management dependency validation error occurred, "
                        + "fix the errors and try again.",
                    innerException: exception.InnerException as Xeption);

            await this.loggingBroker.LogErrorAsync(approvedSigningManagementDependencyValidationException);

            return approvedSigningManagementDependencyValidationException;
        }

        private async ValueTask<ApprovedSigningManagementDependencyException>
            CreateAndLogDependencyExceptionAsync(Xeption exception)
        {
            var approvedSigningManagementDependencyException =
                new ApprovedSigningManagementDependencyException(
                    message: "Approved signing management dependency error occurred, contact support.",
                    innerException: exception.InnerException as Xeption);

            await this.loggingBroker.LogErrorAsync(approvedSigningManagementDependencyException);

            return approvedSigningManagementDependencyException;
        }

        private async ValueTask<ApprovedSigningManagementServiceException>
            CreateAndLogServiceExceptionAsync(Xeption exception)
        {
            var approvedSigningManagementServiceException =
                new ApprovedSigningManagementServiceException(
                    message: "Approved signing management service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(approvedSigningManagementServiceException);

            return approvedSigningManagementServiceException;
        }
    }
}
