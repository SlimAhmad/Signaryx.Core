// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Clients.Approvals.Exceptions;
using Signaryx.Core.Models.Clients.Documents.Exceptions;
using Signaryx.Core.Models.Clients.SignatureIdentities.Exceptions;
using Signaryx.Samples.Blazor.Models.Views.ApprovalViews.Exceptions;
using Xeptions;

namespace Signaryx.Samples.Blazor.Services.Views.ApprovalViews
{
    public partial class ApprovalViewService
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
            catch (InvalidApprovalViewException invalidApprovalViewException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidApprovalViewException);
            }
            catch (DocumentClientValidationException documentClientValidationException)
            {
                throw await CreateAndLogValidationExceptionAsync(
                    documentClientValidationException.InnerException as Xeption);
            }
            catch (SignatureIdentityClientValidationException signatureIdentityClientValidationException)
            {
                throw await CreateAndLogValidationExceptionAsync(
                    signatureIdentityClientValidationException.InnerException as Xeption);
            }
            catch (ApprovalClientValidationException approvalClientValidationException)
            {
                throw await CreateAndLogValidationExceptionAsync(
                    approvalClientValidationException.InnerException as Xeption);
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
            catch (ApprovalClientDependencyException approvalClientDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    approvalClientDependencyException.InnerException as Xeption);
            }
            catch (ApprovalClientServiceException approvalClientServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(
                    approvalClientServiceException.InnerException as Xeption);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                var failedApprovalViewServiceException =
                    new FailedApprovalViewServiceException(
                        message: "Failed approval view service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw await CreateAndLogServiceExceptionAsync(failedApprovalViewServiceException);
            }
        }

        private async ValueTask<ApprovalViewValidationException> CreateAndLogValidationExceptionAsync(
            Xeption exception)
        {
            var approvalViewValidationException =
                new ApprovalViewValidationException(
                    message: "Approval view validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(approvalViewValidationException);

            return approvalViewValidationException;
        }

        private async ValueTask<ApprovalViewDependencyException> CreateAndLogDependencyExceptionAsync(
            Xeption exception)
        {
            var approvalViewDependencyException =
                new ApprovalViewDependencyException(
                    message: "Approval view dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(approvalViewDependencyException);

            return approvalViewDependencyException;
        }

        private async ValueTask<ApprovalViewServiceException> CreateAndLogServiceExceptionAsync(
            Xeption exception)
        {
            var approvalViewServiceException =
                new ApprovalViewServiceException(
                    message: "Approval view service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(approvalViewServiceException);

            return approvalViewServiceException;
        }
    }
}
