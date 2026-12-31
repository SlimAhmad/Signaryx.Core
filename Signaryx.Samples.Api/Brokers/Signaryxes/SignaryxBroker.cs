// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Signaryx.Core.Clients;

namespace Signaryx.Samples.Api.Brokers.Signaryxes
{
    /// <summary>Calls the Signaryx client that Program.cs sets up.</summary>
    public partial class SignaryxBroker : ISignaryxBroker
    {
        private readonly ISignaryxClient signaryxClient;

        public SignaryxBroker(ISignaryxClient signaryxClient) =>
            this.signaryxClient = signaryxClient;
    }
}
