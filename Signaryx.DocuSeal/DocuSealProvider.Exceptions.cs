// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using Signaryx.Abstractions.SigningProviders.Exceptions;
using Signaryx.DocuSeal.Models.Exceptions;
using Xeptions;

namespace Signaryx.DocuSeal
{
    public partial class DocuSealProvider
    {
        private delegate ValueTask<T> ReturningFunction<T>();

        private static async ValueTask<T> TryCatch<T>(ReturningFunction<T> returningFunction)
        {
            try
            {
                return await returningFunction();
            }
            catch (InvalidDocuSealRequestException invalidDocuSealRequestException)
            {
                throw CreateValidationException(invalidDocuSealRequestException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
        }

        private static SigningProviderValidationException CreateValidationException(Xeption exception)
        {
            return new SigningProviderValidationException(
                message: "DocuSeal validation error occurred, fix the errors and try again.",
                innerException: exception);
        }
    }
}
