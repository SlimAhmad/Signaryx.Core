// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities;
using Signaryx.Core.Services.Processings.SignatureIdentities;

namespace Signaryx.Core.Clients.SignatureIdentities
{
    internal partial class SignatureIdentitiesClient : ISignatureIdentitiesClient
    {
        private readonly IServiceScopeFactory serviceScopeFactory;

        public SignatureIdentitiesClient(IServiceScopeFactory serviceScopeFactory) =>
            this.serviceScopeFactory = serviceScopeFactory;

        public async ValueTask<SignatureIdentity> AddSignatureIdentityAsync(
            SignatureIdentity signatureIdentity,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();

        public async ValueTask<SignatureIdentity> RevokeSignatureIdentityAsync(
            Guid signatureIdentityId,
            CancellationToken cancellationToken = default) =>
            throw new NotImplementedException();
    }
}
