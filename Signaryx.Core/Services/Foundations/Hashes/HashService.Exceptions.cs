// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.Hashes.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Foundations.Hashes
{
    internal partial class HashService
    {
        private delegate ValueTask<string> ReturningHashFunction();

        private async ValueTask<string> TryCatch(
            ReturningHashFunction returningHashFunction)
        {
            try
            {
                return await returningHashFunction();
            }
            catch (NullHashContentException nullHashContentException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullHashContentException);
            }
            catch (InvalidHashContentException invalidHashContentException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidHashContentException);
            }
        }

        private async ValueTask<HashValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var hashValidationException =
                new HashValidationException(
                    message: "Hash validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(hashValidationException);

            return hashValidationException;
        }
    }
}
