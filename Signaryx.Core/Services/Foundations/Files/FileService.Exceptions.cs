// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.Files.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Foundations.Files
{
    internal partial class FileService
    {
        private delegate ValueTask<string> ReturningFileReferenceFunction();

        private async ValueTask<string> TryCatch(
            ReturningFileReferenceFunction returningFileReferenceFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningFileReferenceFunction();
            }
            catch (NullFileContentException nullFileContentException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullFileContentException);
            }
            catch (InvalidFileException invalidFileException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidFileException);
            }
        }

        private async ValueTask<FileValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var fileValidationException =
                new FileValidationException(
                    message: "File validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(fileValidationException);

            return fileValidationException;
        }
    }
}
