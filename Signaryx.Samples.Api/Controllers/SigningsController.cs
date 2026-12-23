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
using Signaryx.Core.Models.Services.Foundations.SigningSessions.Exceptions;
using Signaryx.Samples.Api.Authentications;
using Signaryx.Samples.Api.Models.Controllers.Signings;
using Signaryx.Samples.Api.Models.Services.Orchestrations.Signings;
using Signaryx.Samples.Api.Models.Services.Orchestrations.Signings.Exceptions;
using Signaryx.Samples.Api.Services.Orchestrations.Signings;

namespace Signaryx.Samples.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/v1/[controller]")]
    public class SigningsController : RESTFulController
    {
        private const int MaximumRequestSize = 10 * 1024 * 1024;
        private readonly ISigningOrchestrationService signingOrchestrationService;

        public SigningsController(ISigningOrchestrationService signingOrchestrationService) =>
            this.signingOrchestrationService = signingOrchestrationService;

        /// <summary>Stores a PDF and asks DocuSeal to email the signers.</summary>
        [HttpPost]
        [RequestSizeLimit(MaximumRequestSize)]
        public async ValueTask<ActionResult<Signing>> PostSigningAsync(
            [FromForm] SigningForm signingForm,
            CancellationToken cancellationToken)
        {
            try
            {
                Signing submittedSigning =
                    await this.signingOrchestrationService.SubmitSigningAsync(
                        new SigningSubmission
                        {
                            TenantId = User.GetTenantId(),
                            ActorId = User.GetActorId(),
                            DocumentName = signingForm.File?.FileName,
                            Content = signingForm.File?.OpenReadStream(),
                            Signers = signingForm.Signers
                        },
                        cancellationToken);

                return Created(submittedSigning);
            }
            catch (SigningOrchestrationValidationException signingOrchestrationValidationException)
            {
                return BadRequest(signingOrchestrationValidationException.InnerException);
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

        /// <summary>Says what Signaryx knows. A message from DocuSeal changes this by itself.</summary>
        [HttpGet("{signingId:guid}")]
        public async ValueTask<ActionResult<Signing>> GetSigningByIdAsync(
            Guid signingId,
            CancellationToken cancellationToken)
        {
            try
            {
                Signing signing =
                    await this.signingOrchestrationService.RetrieveSigningByIdAsync(
                        User.GetTenantId(), signingId, cancellationToken);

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

        /// <summary>Asks DocuSeal for the latest state, for when a message was lost.</summary>
        [HttpPut("{signingId:guid}/status")]
        public async ValueTask<ActionResult<Signing>> PutSigningStatusAsync(
            Guid signingId,
            CancellationToken cancellationToken)
        {
            try
            {
                Signing signing =
                    await this.signingOrchestrationService.RefreshSigningByIdAsync(
                        User.GetTenantId(), signingId, cancellationToken);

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

        /// <summary>Returns the signed PDF, once everyone has signed.</summary>
        [HttpGet("{signingId:guid}/document")]
        public async ValueTask<ActionResult> GetSignedDocumentAsync(
            Guid signingId,
            CancellationToken cancellationToken)
        {
            try
            {
                SignedDocument signedDocument =
                    await this.signingOrchestrationService.RetrieveSignedDocumentAsync(
                        User.GetTenantId(), signingId, cancellationToken);

                return File(signedDocument.Content, signedDocument.ContentType, signedDocument.Name);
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
    }
}
