// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

namespace Signaryx.Core.Models.Services.Foundations.AuditEvents
{
    public enum AuditEventType
    {
        SessionCreated,
        SessionStarted,
        ParticipantSigned,
        ParticipantDeclined,
        SessionCompleted,
        SessionCancelled,
        ParticipantConfirmed,
        SessionExpired
    }
}
