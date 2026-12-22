// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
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
            catch (UnauthorizedAccessException unauthorizedAccessException)
            {
                var failedFileStorageException =
                    new FailedFileStorageException(
                        message: "Failed file storage error occurred, contact support.",
                        innerException: unauthorizedAccessException,
                        data: unauthorizedAccessException.Data);

                throw await CreateAndLogCriticalDependencyExceptionAsync(failedFileStorageException);
            }
            catch (IOException ioException)
            {
                var failedFileStorageException =
                    new FailedFileStorageException(
                        message: "Failed file storage error occurred, contact support.",
                        innerException: ioException,
                        data: ioException.Data);

                throw await CreateAndLogDependencyExceptionAsync(failedFileStorageException);
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested is false)
            {
                var timeoutException =
                    new TimeoutException("The dependency operation timed out.");

                var timeoutFileException =
                    new TimeoutFileException(
                        message: "Failed file timeout error occurred, contact support.",
                        innerException: timeoutException,
                        data: timeoutException.Data);

                throw await CreateAndLogDependencyExceptionAsync(timeoutFileException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception serviceException)
            {
                var failedFileServiceException =
                    new FailedFileServiceException(
                        message: "Failed file service error occurred, contact support.",
                        innerException: serviceException,
                        data: serviceException.Data);

                throw await CreateAndLogServiceExceptionAsync(failedFileServiceException);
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

        private async ValueTask<FileDependencyException>
            CreateAndLogCriticalDependencyExceptionAsync(Xeption exception)
        {
            var fileDependencyException =
                new FileDependencyException(
                    message: "File dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogCriticalAsync(fileDependencyException);

            return fileDependencyException;
        }

        private async ValueTask<FileDependencyException>
            CreateAndLogDependencyExceptionAsync(Xeption exception)
        {
            var fileDependencyException =
                new FileDependencyException(
                    message: "File dependency error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(fileDependencyException);

            return fileDependencyException;
        }

        private async ValueTask<FileServiceException>
            CreateAndLogServiceExceptionAsync(Xeption exception)
        {
            var fileServiceException =
                new FileServiceException(
                    message: "File service error occurred, contact support.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(fileServiceException);

            return fileServiceException;
        }
    }
}
