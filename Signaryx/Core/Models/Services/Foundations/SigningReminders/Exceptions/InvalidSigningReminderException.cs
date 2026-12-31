// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Xeptions;

namespace Signaryx.Core.Models.Services.Foundations.SigningReminders.Exceptions
{
    public class InvalidSigningReminderException : Xeption
    {
        public InvalidSigningReminderException(string message)
            : base(message)
        { }
    }
}
