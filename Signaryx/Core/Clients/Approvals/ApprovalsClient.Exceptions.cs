// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Clients.Approvals.Exceptions;
using Signaryx.Core.Models.Services.Coordinations.Approvals.Exceptions;
using Xeptions;

namespace Signaryx.Core.Clients.Approvals
{
    internal partial class ApprovalsClient
    {
        private static async ValueTask<T> TryCatch<T>(
            Func<ValueTask<T>> returningFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningFunction();
            }
            catch (ApprovalCoordinationValidationException approvalCoordinationValidationException)
            {
                throw CreateValidationException(approvalCoordinationValidationException);
            }
            catch (ApprovalCoordinationDependencyValidationException approvalCoordinationDependencyValidationException)
            {
                throw CreateValidationException(approvalCoordinationDependencyValidationException);
            }
            catch (ApprovalCoordinationDependencyException approvalCoordinationDependencyException)
            {
                throw CreateDependencyException(approvalCoordinationDependencyException);
            }
            catch (ApprovalCoordinationServiceException approvalCoordinationServiceException)
            {
                throw CreateDependencyException(approvalCoordinationServiceException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                var failedApprovalClientServiceException =
                    new FailedApprovalClientServiceException(
                        message: "Failed approval client service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw new ApprovalClientServiceException(
                    message: "Approval client service error occurred, contact support.",
                    innerException: failedApprovalClientServiceException);
            }
        }

        private static ApprovalClientValidationException CreateValidationException(Xeption exception)
        {
            return new ApprovalClientValidationException(
                message: "Approval client validation error occurred, fix the errors and try again.",
                innerException: exception.InnerException as Xeption);
        }

        private static ApprovalClientDependencyException CreateDependencyException(Xeption exception)
        {
            return new ApprovalClientDependencyException(
                message: "Approval client dependency error occurred, contact support.",
                innerException: exception.InnerException as Xeption);
        }
    }
}
