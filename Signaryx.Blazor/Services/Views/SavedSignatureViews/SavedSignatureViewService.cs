// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Blazor.Brokers.DateTimes;
using Signaryx.Blazor.Brokers.Identifiers;
using Signaryx.Blazor.Brokers.Loggings;
using Signaryx.Blazor.Brokers.Signaryxes;
using Signaryx.Blazor.Models.Views.SavedSignatureViews;
using Signaryx.Core.Models.Services.Foundations.SignatureIdentities;

namespace Signaryx.Blazor.Services.Views.SavedSignatureViews
{
    internal partial class SavedSignatureViewService : ISavedSignatureViewService
    {
        private readonly ISignaryxBroker signaryxBroker;
        private readonly IIdentifierBroker identifierBroker;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public SavedSignatureViewService(
            ISignaryxBroker signaryxBroker,
            IIdentifierBroker identifierBroker,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.signaryxBroker = signaryxBroker;
            this.identifierBroker = identifierBroker;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<SavedSignatureView> AddSavedSignatureViewAsync(
            SavedSignatureView savedSignatureView,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            ValidateSavedSignatureView(savedSignatureView);
            DateTimeOffset now = await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();

            var signatureIdentity = new SignatureIdentity
            {
                Id = await this.identifierBroker.GetIdentifierAsync(cancellationToken),
                TenantId = savedSignatureView.TenantId,
                UserId = savedSignatureView.UserId,
                Name = savedSignatureView.Name,
                Title = savedSignatureView.Title,
                Image = savedSignatureView.Image,
                EffectiveDate = now,
                CreatedDate = now
            };

            SignatureIdentity addedSignatureIdentity =
                await this.signaryxBroker.AddSignatureIdentityAsync(signatureIdentity, cancellationToken);

            savedSignatureView.Id = addedSignatureIdentity.Id;

            return savedSignatureView;
        }, cancellationToken);
    }
}
