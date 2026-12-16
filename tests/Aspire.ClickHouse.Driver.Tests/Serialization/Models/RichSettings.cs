// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Text.Json.Serialization;

namespace Aspire.ClickHouse.Driver.Tests.Serialization.Models;

/// <summary>
/// Rich settings model exercising decimal, nullable reference, dictionary and JsonIgnore properties for
/// the System.Text.Json serialization compatibility tests.
/// </summary>
internal sealed class RichSettings
{
    [JsonPropertyName("endpoint")]
    public string Endpoint { get; set; } = "http://localhost:8123";

    [JsonPropertyName("timeoutSeconds")]
    public int TimeoutSeconds { get; set; } = 30;

    [JsonPropertyName("ratio")]
    public decimal Ratio { get; set; } = 0.75m;

    [JsonPropertyName("retry")]
    public bool Retry { get; set; } = true;

    [JsonPropertyName("notes")]
    public string? Notes { get; set; }

    [JsonPropertyName("headers")]
    public Dictionary<string, string> Headers { get; set; } = new() { ["X-Test"] = "1" };

    [JsonIgnore]
    public string Secret { get; set; } = "hidden";
}
