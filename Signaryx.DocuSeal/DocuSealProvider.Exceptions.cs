// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;
using Signaryx.Abstractions.SigningProviders.Exceptions;
using Signaryx.DocuSeal.Models.Exceptions;
using Xeptions;

namespace Signaryx.DocuSeal
{
    public partial class DocuSealProvider
    {
        private delegate ValueTask<T> ReturningFunction<T>();
        private delegate ValueTask ReturningNothingFunction();

        private static async ValueTask<T> TryCatch<T>(ReturningFunction<T> returningFunction)
        {
            try
            {
                return await returningFunction();
            }
            catch (InvalidDocuSealRequestException invalidDocuSealRequestException)
            {
                throw CreateValidationException(invalidDocuSealRequestException);
            }
            catch (InvalidDocuSealWebhookException invalidDocuSealWebhookException)
            {
                throw CreateValidationException(invalidDocuSealWebhookException);
            }
            catch (InvalidDocuSealAccountException invalidDocuSealAccountException)
            {
                throw CreateDependencyException(invalidDocuSealAccountException);
            }
            catch (FailedDocuSealException failedDocuSealException)
            {
                throw CreateDependencyException(failedDocuSealException);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception exception)
            {
                var failedDocuSealException = new FailedDocuSealException(
                    message: "Failed DocuSeal error occurred, contact support.",
                    innerException: exception);

                throw CreateDependencyException(failedDocuSealException);
            }
        }

        private static async ValueTask TryCatch(ReturningNothingFunction returningNothingFunction)
        {
            await TryCatch(async () =>
            {
                await returningNothingFunction();

                return true;
            });
        }

        private static SigningProviderValidationException CreateValidationException(Xeption exception)
        {
            return new SigningProviderValidationException(
                message: "DocuSeal validation error occurred, fix the errors and try again.",
                innerException: exception);
        }

        private static SigningProviderDependencyException CreateDependencyException(Xeption exception)
        {
            return new SigningProviderDependencyException(
                message: "DocuSeal dependency error occurred, contact support.",
                innerException: exception);
        }
    }
}
