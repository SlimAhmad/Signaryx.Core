// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.SigningReminders.Exceptions
{
    public class NullSigningReminderException : Xeption
    {
        public NullSigningReminderException(string message)
            : base(message)
        { }
    }
}
