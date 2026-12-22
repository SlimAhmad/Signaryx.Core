// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using Signaryx.Core.Clients.Documents;

namespace Signaryx.Core.Clients
{
    public interface ISignaryxClient
    {
        /// <summary>Stores and opens documents.</summary>
        IDocumentsClient Documents { get; }
    }
}
