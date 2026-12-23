// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Clients.SigningCodes.Exceptions;
using Signaryx.Core.Models.Services.Coordinations.SigningCodes.Exceptions;
using Xeptions;

namespace Signaryx.Core.Clients.SigningCodes
{
    internal partial class SigningCodesClient
    {
        private static async ValueTask<T> TryCatch<T>(
            Func<ValueTask<T>> returningFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningFunction();
            }
            catch (SigningCodeCoordinationValidationException signingCodeCoordinationValidationException)
            {
                throw CreateValidationException(signingCodeCoordinationValidationException);
            }
            catch (SigningCodeCoordinationDependencyValidationException signingCodeCoordinationDependencyValidationException)
            {
                throw CreateValidationException(signingCodeCoordinationDependencyValidationException);
            }
        }

        private static SigningCodeClientValidationException CreateValidationException(Xeption exception)
        {
            return new SigningCodeClientValidationException(
                message: "Signing code client validation error occurred, fix the errors and try again.",
                innerException: exception.InnerException as Xeption);
        }
    }
}
