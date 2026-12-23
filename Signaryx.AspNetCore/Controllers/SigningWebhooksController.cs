// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RESTFulSense.Controllers;
using Signaryx.AspNetCore.Services.Orchestrations.Signings;

namespace Signaryx.AspNetCore.Controllers
{
    /// <summary>
    /// Receives messages from the signing vendor. A vendor can't send a signer token. Its messages carry a signature,
    /// which Signaryx checks.
    /// </summary>
    [ApiController]
    [AllowAnonymous]
    [Route("api/signaryx/v1/tenants/{tenantId:guid}/signing-webhooks")]
    public class SigningWebhooksController : RESTFulController
    {
        private const int MaximumRequestSize = 1024 * 1024;
        private readonly ISigningOrchestrationService signingOrchestrationService;

        public SigningWebhooksController(ISigningOrchestrationService signingOrchestrationService) =>
            this.signingOrchestrationService = signingOrchestrationService;

        [HttpPost]
        [RequestSizeLimit(MaximumRequestSize)]
        public ValueTask<ActionResult> PostSigningWebhookAsync(
            Guid tenantId,
            CancellationToken cancellationToken) =>
            throw new NotImplementedException();
    }
}
