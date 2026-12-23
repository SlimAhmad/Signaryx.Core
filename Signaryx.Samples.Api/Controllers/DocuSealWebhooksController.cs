// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RESTFulSense.Controllers;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Core.Models.Services.Foundations.SigningSessions.Exceptions;
using Signaryx.Samples.Api.Models.Services.Orchestrations.Signings;
using Signaryx.Samples.Api.Models.Services.Orchestrations.Signings.Exceptions;
using Signaryx.Samples.Api.Services.Orchestrations.Signings;

namespace Signaryx.Samples.Api.Controllers
{
    // DocuSeal can't send an API key. Its messages carry a signature, which Signaryx checks.
    [ApiController]
    [AllowAnonymous]
    [Route("api/v1/tenants/{tenantId:guid}/docuseal-webhooks")]
    public class DocuSealWebhooksController : RESTFulController
    {
        private const int MaximumRequestSize = 1024 * 1024;
        private readonly ISigningOrchestrationService signingOrchestrationService;

        public DocuSealWebhooksController(ISigningOrchestrationService signingOrchestrationService) =>
            this.signingOrchestrationService = signingOrchestrationService;

        [HttpPost]
        [RequestSizeLimit(MaximumRequestSize)]
        public async ValueTask<ActionResult<Signing>> PostDocuSealWebhookAsync(
            Guid tenantId,
            CancellationToken cancellationToken)
        {
            try
            {
                Signing signing =
                    await this.signingOrchestrationService.ProcessSigningWebhookAsync(
                        tenantId, await ReadSigningWebhookAsync(cancellationToken), cancellationToken);

                return Ok(signing);
            }
            catch (SigningOrchestrationValidationException signingOrchestrationValidationException)
            {
                return BadRequest(signingOrchestrationValidationException.InnerException);
            }
            catch (SigningOrchestrationDependencyValidationException
                signingOrchestrationDependencyValidationException)
                    when (signingOrchestrationDependencyValidationException.InnerException
                        is NotFoundSigningSessionException)
            {
                return NotFound(signingOrchestrationDependencyValidationException.InnerException);
            }
            catch (SigningOrchestrationDependencyValidationException
                signingOrchestrationDependencyValidationException)
            {
                return BadRequest(signingOrchestrationDependencyValidationException.InnerException);
            }
            catch (SigningOrchestrationDependencyException signingOrchestrationDependencyException)
            {
                return InternalServerError(signingOrchestrationDependencyException);
            }
            catch (SigningOrchestrationServiceException signingOrchestrationServiceException)
            {
                return InternalServerError(signingOrchestrationServiceException);
            }
        }

        // The signature covers the exact body, so the body is passed on unchanged.
        private async ValueTask<SigningWebhook> ReadSigningWebhookAsync(CancellationToken cancellationToken)
        {
            using var reader = new StreamReader(Request.Body, Encoding.UTF8);

            return new SigningWebhook
            {
                Body = await reader.ReadToEndAsync(cancellationToken),
                Headers = Request.Headers.ToDictionary(header => header.Key, header => header.Value.ToString())
            };
        }
    }
}
