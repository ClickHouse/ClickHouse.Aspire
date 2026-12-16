// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Text.Json.Serialization;

namespace Aspire.ClickHouse.Driver.Tests.Serialization.Models;

/// <summary>
/// Golden settings model for the System.Text.Json serialization compatibility tests.
/// </summary>
internal sealed class GoldenSettings
{
    [JsonPropertyName("connectionString")]
    public string ConnectionString { get; set; } = "Host=localhost;Port=8123;Database=default";

    [JsonPropertyName("disableHealthChecks")]
    public bool DisableHealthChecks { get; set; }

    [JsonPropertyName("healthCheckTimeoutSeconds")]
    public int HealthCheckTimeoutSeconds { get; set; } = 5;
}
