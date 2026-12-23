// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;

namespace Signaryx.Core.Brokers.DateTimes
{
    internal class DateTimeBroker : IDateTimeBroker
    {
        // PostgreSQL keeps microseconds, so a finer date would no longer equal itself once stored.
        public async ValueTask<DateTimeOffset> GetCurrentDateTimeOffsetAsync()
        {
            DateTimeOffset currentDate = DateTimeOffset.UtcNow;

            return currentDate.AddTicks(-(currentDate.Ticks % TimeSpan.TicksPerMicrosecond));
        }
    }
}
