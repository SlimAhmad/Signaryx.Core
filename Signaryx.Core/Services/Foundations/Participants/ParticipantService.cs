// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Signaryx.Core.Brokers.DateTimes;
using Signaryx.Core.Brokers.Loggings;
using Signaryx.Core.Brokers.Storages;
using Signaryx.Core.Models.Services.Foundations.Participants;

namespace Signaryx.Core.Services.Foundations.Participants
{
    internal partial class ParticipantService : IParticipantService
    {
        private readonly IStorageBroker storageBroker;
        private readonly IDateTimeBroker dateTimeBroker;
        private readonly ILoggingBroker loggingBroker;

        public ParticipantService(
            IStorageBroker storageBroker,
            IDateTimeBroker dateTimeBroker,
            ILoggingBroker loggingBroker)
        {
            this.storageBroker = storageBroker;
            this.dateTimeBroker = dateTimeBroker;
            this.loggingBroker = loggingBroker;
        }

        public ValueTask<Participant> AddParticipantAsync(
            Participant participant,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await ValidateParticipantOnAddAsync(participant);

            return await this.storageBroker.InsertParticipantAsync(
                participant, cancellationToken);
        }, cancellationToken);

        public ValueTask<List<Participant>> RetrieveParticipantsBySigningSessionIdAsync(
            Guid signingSessionId,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            ValidateSigningSessionId(signingSessionId);

            return await this.storageBroker.SelectParticipantsBySigningSessionIdAsync(
                signingSessionId, cancellationToken);
        }, cancellationToken);

        public ValueTask<Participant> ModifyParticipantAsync(
            Participant participant,
            CancellationToken cancellationToken = default) =>
        TryCatch(async () =>
        {
            cancellationToken.ThrowIfCancellationRequested();
            await ValidateParticipantOnModifyAsync(participant);

            Participant maybeParticipant =
                await this.storageBroker.SelectParticipantByIdAsync(
                    participant.Id, cancellationToken);

            ValidateParticipantIsFound(maybeParticipant, participant.Id);
            ValidateAgainstStorageParticipant(participant, maybeParticipant);

            return await this.storageBroker.UpdateParticipantAsync(
                participant, maybeParticipant, cancellationToken);
        }, cancellationToken);
    }
}
