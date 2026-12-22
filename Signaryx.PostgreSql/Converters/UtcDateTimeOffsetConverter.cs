// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Signaryx.PostgreSql.Converters
{
    // Npgsql refuses to write a timestamptz value whose offset is not UTC.
    internal class UtcDateTimeOffsetConverter : ValueConverter<DateTimeOffset, DateTimeOffset>
    {
        public UtcDateTimeOffsetConverter()
            : base(
                dateTimeOffset => dateTimeOffset.ToUniversalTime(),
                dateTimeOffset => dateTimeOffset)
        { }
    }
}
