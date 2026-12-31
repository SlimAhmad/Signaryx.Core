// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Brokers.Codes;
using Signaryx.Core.Brokers.Loggings;

namespace Signaryx.Core.Services.Foundations.Codes
{
    internal partial class CodeService : ICodeService
    {
        private readonly ICodeBroker codeBroker;
        private readonly ILoggingBroker loggingBroker;

        public CodeService(
            ICodeBroker codeBroker,
            ILoggingBroker loggingBroker)
        {
            this.codeBroker = codeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<string> GenerateCodeAsync(
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();

            return await this.codeBroker.GenerateCodeAsync(cancellationToken);
        }, cancellationToken);

        public ValueTask<string> HashCodeAsync(
            string code,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateCode(code);

            return await this.codeBroker.HashCodeAsync(code, cancellationToken);
        }, cancellationToken);

        public ValueTask<bool> VerifyCodeAsync(
            string code,
            string hash,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateOnVerify(code, hash);

            return await this.codeBroker.VerifyCodeAsync(code, hash, cancellationToken);
        }, cancellationToken);
    }
}
