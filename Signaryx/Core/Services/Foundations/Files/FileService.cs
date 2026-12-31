// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Brokers.Files;
using Signaryx.Core.Brokers.Loggings;

namespace Signaryx.Core.Services.Foundations.Files
{
    internal partial class FileService : IFileService
    {
        private readonly IFileBroker fileBroker;
        private readonly ILoggingBroker loggingBroker;

        public FileService(
            IFileBroker fileBroker,
            ILoggingBroker loggingBroker)
        {
            this.fileBroker = fileBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<string> AddFileAsync(
            string filePath,
            Stream content,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateFileOnAdd(filePath, content);

            return await this.fileBroker.WriteFileAsync(
                filePath, content, cancellationToken);
        }, cancellationToken);

        public ValueTask<Stream> RetrieveFileAsync(
            string fileReference,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateFileReference(fileReference);

            return await this.fileBroker.ReadFileAsync(
                fileReference, cancellationToken);
        }, cancellationToken);
    }
}
