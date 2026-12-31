// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System;
using System.Threading.Tasks;

namespace Signaryx.Blazor.Brokers.Loggings
{
    internal interface ILoggingBroker
    {
        ValueTask LogErrorAsync(Exception exception);
    }
}
