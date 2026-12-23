// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;
using Signaryx.Abstractions.SigningProviders;
using Signaryx.Core.Models.Services.Foundations.ProviderRequests;
using Signaryx.Core.Models.Services.Orchestrations.ProviderRequests.Exceptions;

namespace Signaryx.Core.Services.Orchestrations.ProviderRequests
{
    internal partial class ProviderRequestOrchestrationService
    {
        private static void ValidateSigningRequestIsNotNull(SigningRequest signingRequest)
        {
            if (signingRequest is null)
            {
                throw new NullProviderRequestOrchestrationException(
                    message: "Signing request is null.");
            }
        }

        private async ValueTask ValidateProviderAsync(string providerName, CancellationToken cancellationToken)
        {
            string currentProviderName =
                await this.signingRequestService.RetrieveProviderNameAsync(cancellationToken);

            Validate(
                (Rule: IsOtherProvider(providerName, currentProviderName),
                Parameter: nameof(ProviderRequest.ProviderName)));
        }

        private static dynamic IsOtherProvider(string providerName, string currentProviderName) => new
        {
            Condition = providerName != currentProviderName,
            Message = $"Provider {providerName} is not set up"
        };

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidProviderRequestOrchestrationException =
                new InvalidProviderRequestOrchestrationException(
                    message: "Provider request is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidProviderRequestOrchestrationException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidProviderRequestOrchestrationException.ThrowIfContainsErrors();
        }
    }
}
