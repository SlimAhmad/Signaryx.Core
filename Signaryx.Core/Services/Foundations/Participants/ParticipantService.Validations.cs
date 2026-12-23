// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Threading.Tasks;
using Signaryx.Core.Models.Services.Foundations.Participants;
using Signaryx.Core.Models.Services.Foundations.Participants.Exceptions;

namespace Signaryx.Core.Services.Foundations.Participants
{
    internal partial class ParticipantService
    {
        private async ValueTask ValidateParticipantOnAddAsync(Participant participant)
        {
            ValidateParticipantIsNotNull(participant);

            Validate(
                (Rule: IsInvalid(participant.Id), Parameter: nameof(Participant.Id)),
                (Rule: IsInvalid(participant.TenantId), Parameter: nameof(Participant.TenantId)),

                (Rule: IsInvalid(participant.SigningSessionId),
                Parameter: nameof(Participant.SigningSessionId)),

                (Rule: IsInvalid(participant.Name), Parameter: nameof(Participant.Name)),
                (Rule: IsInvalid(participant.Email), Parameter: nameof(Participant.Email)),

                (Rule: IsInvalid(participant.SigningOrder),
                Parameter: nameof(Participant.SigningOrder)),

                (Rule: IsInvalid(participant.CreatedDate),
                Parameter: nameof(Participant.CreatedDate)),

                (Rule: IsLongerThan(participant.Name, maxLength: 255),
                Parameter: nameof(Participant.Name)),

                (Rule: IsLongerThan(participant.Email, maxLength: 320),
                Parameter: nameof(Participant.Email)),

                (Rule: IsLongerThan(participant.Role, maxLength: 255),
                Parameter: nameof(Participant.Role)),

                (Rule: IsNotEmail(participant.Email), Parameter: nameof(Participant.Email)),
                (Rule: IsNotPending(participant.Status), Parameter: nameof(Participant.Status)),

                (Rule: IsNotEmpty(participant.ConfirmedDate),
                Parameter: nameof(Participant.ConfirmedDate)),

                (Rule: IsNotEmpty(participant.RemindedDate),
                Parameter: nameof(Participant.RemindedDate)),

                (Rule: IsNotEmpty(participant.CompletedDate),
                Parameter: nameof(Participant.CompletedDate)));

            Validate(
                (Rule: await IsNotRecentAsync(participant.CreatedDate),
                Parameter: nameof(Participant.CreatedDate)));
        }

        private static void ValidateSigningSessionId(Guid signingSessionId) =>
            Validate((Rule: IsInvalid(signingSessionId), Parameter: nameof(Participant.SigningSessionId)));

        private async ValueTask ValidateParticipantOnModifyAsync(Participant participant)
        {
            ValidateParticipantIsNotNull(participant);

            if (IsReminder(participant))
            {
                await ValidateReminderAsync(participant);
            }
            else if (participant.Status is ParticipantStatus.Pending)
            {
                await ValidateConfirmationAsync(participant);
            }
            else
            {
                await ValidateCompletionAsync(participant);
            }
        }

        // Only one of the dates changes at a time, so the newest one shows what happened.
        private static bool IsReminder(Participant participant)
        {
            return participant.Status is ParticipantStatus.Pending
                && participant.RemindedDate is not null
                && (participant.ConfirmedDate is null
                    || participant.RemindedDate > participant.ConfirmedDate);
        }

        private async ValueTask ValidateReminderAsync(Participant participant)
        {
            Validate(
                (Rule: IsInvalid(participant.Id), Parameter: nameof(Participant.Id)),

                (Rule: IsTooEarly(participant.CompletedDate),
                Parameter: nameof(Participant.CompletedDate)));

            Validate(
                (Rule: await IsNotRecentAsync(participant.RemindedDate.Value),
                Parameter: nameof(Participant.RemindedDate)));
        }

        private async ValueTask ValidateConfirmationAsync(Participant participant)
        {
            Validate(
                (Rule: IsInvalid(participant.Id), Parameter: nameof(Participant.Id)),

                (Rule: IsInvalid(participant.ConfirmedDate.GetValueOrDefault()),
                Parameter: nameof(Participant.ConfirmedDate)),

                (Rule: IsTooEarly(participant.CompletedDate),
                Parameter: nameof(Participant.CompletedDate)));

            Validate(
                (Rule: await IsNotRecentAsync(participant.ConfirmedDate.Value),
                Parameter: nameof(Participant.ConfirmedDate)));
        }

        private async ValueTask ValidateCompletionAsync(Participant participant)
        {
            Validate(
                (Rule: IsInvalid(participant.Id), Parameter: nameof(Participant.Id)),

                (Rule: IsInvalid(participant.CompletedDate.GetValueOrDefault()),
                Parameter: nameof(Participant.CompletedDate)));

            Validate(
                (Rule: await IsNotRecentAsync(participant.CompletedDate.Value),
                Parameter: nameof(Participant.CompletedDate)));
        }

        private static void ValidateParticipantIsFound(Participant maybeParticipant, Guid participantId)
        {
            if (maybeParticipant is null)
            {
                throw new NotFoundParticipantException(
                    message: $"Participant with id {participantId} was not found.");
            }
        }

        // A participant completes once, so only the status and the dates that Signaryx fills in may change.
        private static void ValidateAgainstStorageParticipant(
            Participant participant,
            Participant storageParticipant)
        {
            Validate(
                (Rule: IsChanged(participant.TenantId, storageParticipant.TenantId),
                Parameter: nameof(Participant.TenantId)),

                (Rule: IsChanged(participant.SigningSessionId, storageParticipant.SigningSessionId),
                Parameter: nameof(Participant.SigningSessionId)),

                (Rule: IsChanged(participant.Name, storageParticipant.Name),
                Parameter: nameof(Participant.Name)),

                (Rule: IsChanged(participant.Email, storageParticipant.Email),
                Parameter: nameof(Participant.Email)),

                (Rule: IsChanged(participant.Role, storageParticipant.Role),
                Parameter: nameof(Participant.Role)),

                (Rule: IsChanged(participant.SigningOrder, storageParticipant.SigningOrder),
                Parameter: nameof(Participant.SigningOrder)),

                (Rule: IsChanged(participant.RequiresCode, storageParticipant.RequiresCode),
                Parameter: nameof(Participant.RequiresCode)),

                (Rule: IsConfirmedDateChanged(participant, storageParticipant),
                Parameter: nameof(Participant.ConfirmedDate)),

                (Rule: IsRemindedDateChanged(participant, storageParticipant),
                Parameter: nameof(Participant.RemindedDate)),

                (Rule: IsAlreadyReminded(participant, storageParticipant),
                Parameter: nameof(Participant.RemindedDate)),

                (Rule: IsChanged(participant.CreatedDate, storageParticipant.CreatedDate),
                Parameter: nameof(Participant.CreatedDate)),

                (Rule: IsAlreadyCompleted(storageParticipant.Status),
                Parameter: nameof(Participant.Status)));
        }

        private static void ValidateParticipantIsNotNull(Participant participant)
        {
            if (participant is null)
            {
                throw new NullParticipantException(
                    message: "Participant is null.");
            }
        }

        private static dynamic IsInvalid(Guid id) => new
        {
            Condition = id == Guid.Empty,
            Message = "Required"
        };

        private static dynamic IsInvalid(string text) => new
        {
            Condition = String.IsNullOrWhiteSpace(text),
            Message = "Required"
        };

        private static dynamic IsInvalid(int signingOrder) => new
        {
            Condition = signingOrder < 1,
            Message = "Must be 1 or higher"
        };

        private static dynamic IsInvalid(DateTimeOffset date) => new
        {
            Condition = date == default,
            Message = "Required"
        };

        private static dynamic IsLongerThan(string text, int maxLength) => new
        {
            Condition = text?.Length > maxLength,
            Message = $"Must be {maxLength} characters or fewer"
        };

        private static dynamic IsNotEmail(string email) => new
        {
            Condition = String.IsNullOrWhiteSpace(email) is false && IsEmail(email) is false,
            Message = "Must be an email address"
        };

        private static bool IsEmail(string email) =>
            MailAddress.TryCreate(email, out MailAddress address) && address.Address == email;

        private static dynamic IsNotPending(ParticipantStatus status) => new
        {
            Condition = status != ParticipantStatus.Pending,
            Message = "Must be Pending when added"
        };

        private static dynamic IsNotEmpty(DateTimeOffset? date) => new
        {
            Condition = date is not null,
            Message = "Must be empty when added"
        };

        private static dynamic IsTooEarly(DateTimeOffset? completedDate) => new
        {
            Condition = completedDate is not null,
            Message = "Must be empty until signed or declined"
        };

        private static dynamic IsAlreadyCompleted(ParticipantStatus storageStatus) => new
        {
            Condition = storageStatus != ParticipantStatus.Pending,
            Message = "Already signed or declined"
        };

        private static dynamic IsConfirmedDateChanged(
            Participant participant,
            Participant storageParticipant) => new
        {
            Condition = (IsReminder(participant) || participant.Status is not ParticipantStatus.Pending)
                && participant.ConfirmedDate != storageParticipant.ConfirmedDate,

            Message = "Must not change"
        };

        private static dynamic IsRemindedDateChanged(
            Participant participant,
            Participant storageParticipant) => new
        {
            Condition = IsReminder(participant) is false
                && participant.RemindedDate != storageParticipant.RemindedDate,

            Message = "Must not change"
        };

        // Another request can record a reminder after this one read the participant.
        private static dynamic IsAlreadyReminded(
            Participant participant,
            Participant storageParticipant) => new
        {
            Condition = IsReminder(participant)
                && storageParticipant.RemindedDate > participant.RemindedDate.Value.AddHours(-23),

            Message = "Already reminded in the last 23 hours"
        };

        private static dynamic IsChanged<T>(T value, T storageValue) => new
        {
            Condition = EqualityComparer<T>.Default.Equals(value, storageValue) is false,
            Message = "Must not change"
        };

        private async ValueTask<dynamic> IsNotRecentAsync(DateTimeOffset date)
        {
            DateTimeOffset currentDateTime =
                await this.dateTimeBroker.GetCurrentDateTimeOffsetAsync();

            TimeSpan timeDifference = (currentDateTime - date).Duration();

            return new
            {
                Condition = timeDifference > TimeSpan.FromSeconds(60),
                Message = "Date is not recent"
            };
        }

        private static void Validate(params (dynamic Rule, string Parameter)[] validations)
        {
            var invalidParticipantException =
                new InvalidParticipantException(
                    message: "Participant is invalid, fix the errors and try again.");

            foreach ((dynamic rule, string parameter) in validations)
            {
                if (rule.Condition)
                {
                    invalidParticipantException.UpsertDataList(
                        key: parameter,
                        value: rule.Message);
                }
            }

            invalidParticipantException.ThrowIfContainsErrors();
        }
    }
}
