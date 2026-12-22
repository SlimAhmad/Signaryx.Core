// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.Pdfs.Exceptions;
using Signaryx.Core.Models.Services.Foundations.SignatureFields.Exceptions;
using Signaryx.Core.Models.Services.Orchestrations.SignatureFields.Exceptions;
using Xeptions;

namespace Signaryx.Core.Services.Orchestrations.SignatureFields
{
    internal partial class SignatureFieldOrchestrationService
    {
        private delegate ValueTask<T> ReturningFunction<T>();

        private async ValueTask<T> TryCatch<T>(
            ReturningFunction<T> returningFunction,
            CancellationToken cancellationToken)
        {
            try
            {
                return await returningFunction();
            }
            catch (NullSignatureFieldOrchestrationException nullSignatureFieldOrchestrationException)
            {
                throw await CreateAndLogValidationExceptionAsync(nullSignatureFieldOrchestrationException);
            }
            catch (InvalidSignatureFieldOrchestrationException invalidSignatureFieldOrchestrationException)
            {
                throw await CreateAndLogValidationExceptionAsync(invalidSignatureFieldOrchestrationException);
            }
            catch (SignatureFieldValidationException signatureFieldValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(signatureFieldValidationException);
            }
            catch (SignatureFieldDependencyValidationException signatureFieldDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(signatureFieldDependencyValidationException);
            }
            catch (PdfValidationException pdfValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(pdfValidationException);
            }
            catch (PdfDependencyValidationException pdfDependencyValidationException)
            {
                throw await CreateAndLogDependencyValidationExceptionAsync(pdfDependencyValidationException);
            }
            catch (SignatureFieldDependencyException signatureFieldDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(signatureFieldDependencyException);
            }
            catch (SignatureFieldServiceException signatureFieldServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(signatureFieldServiceException);
            }
            catch (PdfDependencyException pdfDependencyException)
            {
                throw await CreateAndLogDependencyExceptionAsync(pdfDependencyException);
            }
            catch (PdfServiceException pdfServiceException)
            {
                throw await CreateAndLogDependencyExceptionAsync(pdfServiceException);
            }
        }

        private async ValueTask<SignatureFieldOrchestrationValidationException>
            CreateAndLogValidationExceptionAsync(Xeption exception)
        {
            var signatureFieldOrchestrationValidationException =
                new SignatureFieldOrchestrationValidationException(
                    message: "Signature field orchestration validation error occurred, fix the errors and try again.",
                    innerException: exception);

            await this.loggingBroker.LogErrorAsync(signatureFieldOrchestrationValidationException);

            return signatureFieldOrchestrationValidationException;
        }

        private async ValueTask<SignatureFieldOrchestrationDependencyValidationException>
            CreateAndLogDependencyValidationExceptionAsync(Xeption exception)
        {
            var signatureFieldOrchestrationDependencyValidationException =
                new SignatureFieldOrchestrationDependencyValidationException(
                    message: "Signature field orchestration dependency validation error occurred, fix the errors and try again.",
                    innerException: exception.InnerException as Xeption);

            await this.loggingBroker.LogErrorAsync(signatureFieldOrchestrationDependencyValidationException);

            return signatureFieldOrchestrationDependencyValidationException;
        }

        private async ValueTask<SignatureFieldOrchestrationDependencyException>
            CreateAndLogDependencyExceptionAsync(Xeption exception)
        {
            var signatureFieldOrchestrationDependencyException =
                new SignatureFieldOrchestrationDependencyException(
                    message: "Signature field orchestration dependency error occurred, contact support.",
                    innerException: exception.InnerException as Xeption);

            await this.loggingBroker.LogErrorAsync(signatureFieldOrchestrationDependencyException);

            return signatureFieldOrchestrationDependencyException;
        }
    }
}
