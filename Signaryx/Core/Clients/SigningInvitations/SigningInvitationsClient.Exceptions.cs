// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Clients.SigningInvitations.Exceptions;
using Signaryx.Core.Models.Services.Managements.SigningInvitations.Exceptions;
using Xeptions;

namespace Signaryx.Core.Clients.SigningInvitations
{
    internal partial class SigningInvitationsClient
    {
        private static async ValueTask<T> TryCatch<T>(
            Func<ValueTask<T>> returningFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningFunction();
            }
            catch (SigningInvitationManagementValidationException signingInvitationManagementValidationException)
            {
                throw CreateValidationException(signingInvitationManagementValidationException);
            }
            catch (
                SigningInvitationManagementDependencyValidationException
                    signingInvitationManagementDependencyValidationException)
            {
                throw CreateValidationException(signingInvitationManagementDependencyValidationException);
            }
            catch (SigningInvitationManagementDependencyException signingInvitationManagementDependencyException)
            {
                throw CreateDependencyException(signingInvitationManagementDependencyException);
            }
            catch (SigningInvitationManagementServiceException signingInvitationManagementServiceException)
            {
                throw CreateDependencyException(signingInvitationManagementServiceException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                var failedSigningInvitationClientServiceException =
                    new FailedSigningInvitationClientServiceException(
                        message: "Failed signing invitation client service error occurred, contact support.",
                        innerException: exception,
                        data: exception.Data);

                throw new SigningInvitationClientServiceException(
                    message: "Signing invitation client service error occurred, contact support.",
                    innerException: failedSigningInvitationClientServiceException);
            }
        }

        private static SigningInvitationClientValidationException CreateValidationException(Xeption exception)
        {
            return new SigningInvitationClientValidationException(
                message: "Signing invitation client validation error occurred, fix the errors and try again.",
                innerException: exception.InnerException as Xeption);
        }

        private static SigningInvitationClientDependencyException CreateDependencyException(Xeption exception)
        {
            return new SigningInvitationClientDependencyException(
                message: "Signing invitation client dependency error occurred, contact support.",
                innerException: exception.InnerException as Xeption);
        }
    }
}
