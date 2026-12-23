// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Signaryx.AspNetCore.Models.Services.Orchestrations.Signings.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Documents.Exceptions;
using Signaryx.Core.Models.Services.Foundations.Participants.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SigningCodes.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SigningSessions.Exceptions;
using Signaryx.Core.Models.Services.Processings.Participants.Exceptions;

namespace Signaryx.AspNetCore.Controllers
{
    public partial class SigningsController
    {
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
                NotFoundDocumentException => NotFound(exception),
                NotFoundParticipantProcessingException => NotFound(exception),
                LockedSigningSessionException => Locked(exception),
                LockedParticipantException => Locked(exception),
                LockedSigningCodeException => Locked(exception),
                AlreadyExistsDocumentException => Conflict(exception),
                _ => BadRequest(exception)
            };
        }
    }
}
