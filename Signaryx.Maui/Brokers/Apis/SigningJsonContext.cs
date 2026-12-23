// ---------------------------------------------------------------
// Copyright (c) 2026 SlimAhmad
// Licensed under the MIT License
// ---------------------------------------------------------------

using System.Text.Json.Serialization;
using Signaryx.Maui.Models.Services.Foundations.Signings;

namespace Signaryx.Maui.Brokers.Apis
{
    // Written at build time, because trimmed mobile apps can't inspect types while they run.
    [JsonSourceGenerationOptions(System.Text.Json.JsonSerializerDefaults.Web, UseStringEnumConverter = true)]
    [JsonSerializable(typeof(Signing))]
    [JsonSerializable(typeof(SigningCodeDelivery))]
    [JsonSerializable(typeof(SigningPageAddress))]
    [JsonSerializable(typeof(SigningCodeForm))]
    [JsonSerializable(typeof(SignatureForm))]
    [JsonSerializable(typeof(DeclineForm))]
    internal partial class SigningJsonContext : JsonSerializerContext
    { }
}
