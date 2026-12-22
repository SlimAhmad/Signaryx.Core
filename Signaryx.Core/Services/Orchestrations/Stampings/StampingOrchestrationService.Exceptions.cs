// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Orchestrations.Stampings.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Orchestrations.Stampings
{
    internal partial class StampingOrchestrationService
    {
        private delegate ValueTask<Stream> ReturningPdfFunction();

        private async ValueTask<Stream> TryCatch(
            ReturningPdfFunction returningPdfFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningPdfFunction();
            }
            catch (NullStampingOrchestrationException nullStampingOrchestrationException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullStampingOrchestrationException);
            }
            catch (InvalidStampingOrchestrationException invalidStampingOrchestrationException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidStampingOrchestrationException);
            }
        }

        private async ValueTask<StampingOrchestrationValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var stampingOrchestrationValidationException =
                new StampingOrchestrationValidationException(
                    message: "Stamping orchestration validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(stampingOrchestrationValidationException);

            return stampingOrchestrationValidationException;
        }
    }
}
