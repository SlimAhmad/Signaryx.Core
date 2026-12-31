// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Clients.ApprovedSignings.Exceptions;
using Signaryx.Core.Models.Services.Managements.ApprovedSignings.Exceptions;
using Xeptions;

namespace Signaryx.Core.Clients.ApprovedSignings
{
    internal partial class ApprovedSigningsClient
    {
        private static async ValueTask<T> TryCatch<T>(
            Func<ValueTask<T>> returningFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningFunction();
            }
            catch (ApprovedSigningManagementValidationException approvedSigningManagementValidationException)
            {
                throw CreateValidationException(approvedSigningManagementValidationException);
            }
            catch (ApprovedSigningManagementDependencyValidationException approvedSigningManagementDependencyValidationException)
            {
                throw CreateValidationException(approvedSigningManagementDependencyValidationException);
            }
            catch (ApprovedSigningManagementDependencyException approvedSigningManagementDependencyException)
            {
                throw CreateDependencyException(approvedSigningManagementDependencyException);
            }
            catch (ApprovedSigningManagementServiceException approvedSigningManagementServiceException)
            {
                throw CreateDependencyException(approvedSigningManagementServiceException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                var failedApprovedSigningClientServiceException =
                    new FailedApprovedSigningClientServiceException(
                        message: "Failed approved signing client service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw new ApprovedSigningClientServiceException(
                    message: "Approved signing client service error occurred, contact support.",
                    innerException: failedApprovedSigningClientServiceException);
            }
        }

        private static ApprovedSigningClientValidationException CreateValidationException(Xeption exception)
        {
            return new ApprovedSigningClientValidationException(
                message: "Approved signing client validation error occurred, fix the errors and try again.",
                innerException: exception.InnerException as Xeption);
        }

        private static ApprovedSigningClientDependencyException CreateDependencyException(Xeption exception)
        {
            return new ApprovedSigningClientDependencyException(
                message: "Approved signing client dependency error occurred, contact support.",
                innerException: exception.InnerException as Xeption);
        }
    }
}
