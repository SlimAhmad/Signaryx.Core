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
using Signaryx.AspNetCore.Authentications;
using Signaryx.AspNetCore.Models.Controllers.Signings;
using Signaryx.AspNetCore.Models.Services.Orchestrations.Signings;
using Signaryx.AspNetCore.Services.Orchestrations.Signings;

namespace Signaryx.AspNetCore.Controllers
{
    /// <summary>
    /// Lets one participant follow and finish one signing session. The signer token says which one, so there are no ids
    /// in the routes.
    /// </summary>
    [ApiController]
    [Authorize(Policy = SignerAuthentication.PolicyName)]
    [Route("api/signaryx/v1/signings/current")]
    [RequestSizeLimit(MaximumRequestSize)]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public partial class SigningsController : RESTFulController
    {
        // A signature image of 1 MB takes a third more in JSON.
        private const int MaximumRequestSize = 2 * 1024 * 1024;
        private readonly ISigningOrchestrationService signingOrchestrationService;

        public SigningsController(ISigningOrchestrationService signingOrchestrationService) =>
            this.signingOrchestrationService = signingOrchestrationService;

        /// <summary>Shows the signer what they are asked to sign, and whether it is their turn.</summary>
        [HttpGet]
        public ValueTask<ActionResult<Signing>> GetSigningAsync(
            CancellationToken cancellationToken) =>
            throw new NotImplementedException();

        /// <summary>Returns the file to sign or, once everyone signed, the signed file.</summary>
        [HttpGet("document")]
        public ValueTask<ActionResult> GetSigningDocumentAsync(
            CancellationToken cancellationToken) =>
            throw new NotImplementedException();

        /// <summary>Sends the signer a one-time code.</summary>
        [HttpPost("codes")]
        public ValueTask<ActionResult<SigningCodeDelivery>> PostSigningCodeAsync(
            CancellationToken cancellationToken) =>
            throw new NotImplementedException();

        /// <summary>Checks the one-time code that the signer entered.</summary>
        [HttpPost("confirmations")]
        public ValueTask<ActionResult<Signing>> PostConfirmationAsync(
            SigningCodeForm signingCodeForm,
            CancellationToken cancellationToken) =>
            throw new NotImplementedException();

        /// <summary>Signs the document.</summary>
        [HttpPost("signatures")]
        public ValueTask<ActionResult<Signing>> PostSignatureAsync(
            SignatureForm signatureForm,
            CancellationToken cancellationToken) =>
            throw new NotImplementedException();

        /// <summary>Declines to sign, which closes the signing session.</summary>
        [HttpPost("declines")]
        public ValueTask<ActionResult<Signing>> PostDeclineAsync(
            DeclineForm declineForm,
            CancellationToken cancellationToken) =>
            throw new NotImplementedException();
    }
}
