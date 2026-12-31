// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Brokers.Hashes;
using Signaryx.Core.Brokers.Loggings;

namespace Signaryx.Core.Services.Foundations.Hashes
{
    internal partial class HashService : IHashService
    {
        private readonly IHashBroker hashBroker;
        private readonly ILoggingBroker loggingBroker;

        public HashService(
            IHashBroker hashBroker,
            ILoggingBroker loggingBroker)
        {
            this.hashBroker = hashBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<string> GenerateHashAsync(
            Stream content,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateContent(content);

            return await this.hashBroker.ComputeSha256HashAsync(
                content, cancellationToken);
        }, cancellationToken);
    }
}
