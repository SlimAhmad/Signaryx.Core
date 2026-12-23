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
using Signaryx.AspNetCore.Models.Services.Orchestrations.Signings.Exceptions;
using Signaryx.AspNetCore.Services.Orchestrations.Signings;
using Signaryx.Core.Models.Services.Foundations.SigningSessions.Exceptions;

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
        public async ValueTask<ActionResult> PostSigningWebhookAsync(
            Guid tenantId,
            CancellationToken cancellationToken)
        {
            return await TryCatch(async () =>
            {
                await this.signingOrchestrationService.ProcessSigningWebhookAsync(
                    tenantId, await ReadSigningWebhookAsync(cancellationToken), cancellationToken);

                return Ok();
            });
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

        private async ValueTask<ActionResult> TryCatch(Func<ValueTask<ActionResult>> returningFunction)
        {
            try
            {
                return await returningFunction();
            }
            catch (SigningOrchestrationValidationException signingOrchestrationValidationException)
            {
                return MapToUserError(signingOrchestrationValidationException.InnerException);
            }
            catch (SigningOrchestrationDependencyValidationException signingOrchestrationDependencyValidationException)
            {
                return MapToUserError(signingOrchestrationDependencyValidationException.InnerException);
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

        private ActionResult MapToUserError(Exception exception)
        {
            return exception switch
            {
                NotFoundSigningOrchestrationException => NotFound(exception),
                NotFoundSigningSessionException => NotFound(exception),
                _ => BadRequest(exception)
            };
        }
    }
}
