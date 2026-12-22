// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Clients.SignatureIdentities.Exceptions;
using Signaryx.Core.Models.Services.Processings.SignatureIdentities.Exceptions;
using Xeptions;

namespace Signaryx.Core.Clients.SignatureIdentities
{
    internal partial class SignatureIdentitiesClient
    {
        private static async ValueTask<T> TryCatch<T>(
            Func<ValueTask<T>> returningFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningFunction();
            }
            catch (SignatureIdentityProcessingValidationException signatureIdentityProcessingValidationException)
            {
                throw CreateValidationException(signatureIdentityProcessingValidationException);
            }
            catch (SignatureIdentityProcessingDependencyValidationException signatureIdentityProcessingDependencyValidationException)
            {
                throw CreateValidationException(signatureIdentityProcessingDependencyValidationException);
            }
        }

        private static SignatureIdentityClientValidationException CreateValidationException(Xeption exception)
        {
            return new SignatureIdentityClientValidationException(
                message: "Signature identity client validation error occurred, fix the errors and try again.",
                innerException: exception.InnerException as Xeption);
        }
    }
}
