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
using Signaryx.AspNetCore.Models.Services.Foundations.SignerTokens;
using Signaryx.AspNetCore.Models.Services.Orchestrations.Signings;
using Signaryx.AspNetCore.Services.Orchestrations.Signings;
using Signaryx.Core.Models.Services.Orchestrations.SigningSessions;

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
        private const int MaximumUserAgentLength = 512;
        private readonly ISigningOrchestrationService signingOrchestrationService;

        public SigningsController(ISigningOrchestrationService signingOrchestrationService) =>
            this.signingOrchestrationService = signingOrchestrationService;

        /// <summary>Shows the signer what they are asked to sign, and whether it is their turn.</summary>
        [HttpGet]
        public async ValueTask<ActionResult<Signing>> GetSigningAsync(
            CancellationToken cancellationToken)
        {
            return await TryCatch(async () =>
            {
                Signing signing =
                    await this.signingOrchestrationService.RetrieveSigningAsync(
                        CreateSigningAction(), cancellationToken);

                return Ok(signing);
            });
        }

        /// <summary>Returns the file to sign or, once everyone signed, the signed file.</summary>
        [HttpGet("document")]
        public async ValueTask<ActionResult> GetSigningDocumentAsync(
            CancellationToken cancellationToken)
        {
            return await TryCatch(async () =>
            {
                SigningDocument signingDocument =
                    await this.signingOrchestrationService.RetrieveSigningDocumentAsync(
                        CreateSigningAction(), cancellationToken);

                return File(signingDocument.Content, signingDocument.ContentType, signingDocument.Name);
            });
        }

        /// <summary>
        /// Finds the signing vendor's page for this signer. Only for sessions whose signatures a vendor collects.
        /// </summary>
        [HttpGet("page")]
        public async ValueTask<ActionResult<SigningPage>> GetSigningPageAsync(
            CancellationToken cancellationToken)
        {
            return await TryCatch(async () =>
            {
                Uri address =
                    await this.signingOrchestrationService.RetrieveSigningPageAsync(
                        CreateSigningAction(), cancellationToken);

                var signingPage = new SigningPage();
                signingPage.Address = address;

                return Ok(signingPage);
            });
        }

        /// <summary>Sends the signer a one-time code.</summary>
        [HttpPost("codes")]
        public async ValueTask<ActionResult<SigningCodeDelivery>> PostSigningCodeAsync(
            CancellationToken cancellationToken)
        {
            return await TryCatch(async () =>
            {
                DateTimeOffset expirationDate =
                    await this.signingOrchestrationService.AddSigningCodeAsync(
                        CreateSigningAction(), cancellationToken);

                var signingCodeDelivery = new SigningCodeDelivery();
                signingCodeDelivery.ExpirationDate = expirationDate;

                return Created(signingCodeDelivery);
            });
        }

        /// <summary>Checks the one-time code that the signer entered.</summary>
        [HttpPost("confirmations")]
        public async ValueTask<ActionResult<Signing>> PostConfirmationAsync(
            SigningCodeForm signingCodeForm,
            CancellationToken cancellationToken)
        {
            return await TryCatch(async () =>
            {
                Signing signing =
                    await this.signingOrchestrationService.ConfirmSigningCodeAsync(
                        CreateSigningAction(), signingCodeForm.Code, cancellationToken);

                return Created(signing);
            });
        }

        /// <summary>Signs the document.</summary>
        [HttpPost("signatures")]
        public async ValueTask<ActionResult<Signing>> PostSignatureAsync(
            SignatureForm signatureForm,
            CancellationToken cancellationToken)
        {
            return await TryCatch(async () =>
            {
                Signing signing =
                    await this.signingOrchestrationService.SignDocumentAsync(
                        CreateSigningAction(), signatureForm.Image, cancellationToken);

                return Created(signing);
            });
        }

        /// <summary>Declines to sign, which closes the signing session.</summary>
        [HttpPost("declines")]
        public async ValueTask<ActionResult<Signing>> PostDeclineAsync(
            DeclineForm declineForm,
            CancellationToken cancellationToken)
        {
            return await TryCatch(async () =>
            {
                Signing signing =
                    await this.signingOrchestrationService.DeclineDocumentAsync(
                        CreateSigningAction(declineForm.Reason), cancellationToken);

                return Created(signing);
            });
        }

        // Who signs comes only from the signer token, never from the request itself.
        private SigningAction CreateSigningAction(string detail = null)
        {
            Signer signer = User.GetSigner();
            string userAgent = Request.Headers.UserAgent.ToString();

            return new SigningAction
            {
                TenantId = signer.TenantId,
                SigningSessionId = signer.SigningSessionId,
                ParticipantId = signer.ParticipantId,
                ActorId = signer.ParticipantId.ToString(),
                Detail = detail,
                IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(),

                UserAgent = userAgent.Length > MaximumUserAgentLength
                    ? userAgent[..MaximumUserAgentLength]
                    : userAgent
            };
        }
    }
}
