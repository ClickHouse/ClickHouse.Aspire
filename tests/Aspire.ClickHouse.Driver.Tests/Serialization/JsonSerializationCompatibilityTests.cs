// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Text.Json;
using Aspire.ClickHouse.Driver.Tests.Serialization.Models;
using Xunit;

namespace Aspire.ClickHouse.Driver.Tests.Serialization;

/// <summary>
/// Golden compatibility tests for System.Text.Json serialization: upgrading System.Text.Json to
/// 10.0.16 must not change the JSON produced for the settings models used by the integration.
/// </summary>
public class JsonSerializationCompatibilityTests
{
    [Fact]
    public void Serialize_GoldenSettings_ProducesUnchangedJson()
    {
        const string expected =
            "{\"connectionString\":\"Host=localhost;Port=8123;Database=default\",\"disableHealthChecks\":false,\"healthCheckTimeoutSeconds\":5}";

        var json = JsonSerializer.Serialize(new GoldenSettings());

        Assert.Equal(expected, json);

        var roundTrip = JsonSerializer.Deserialize<GoldenSettings>(json);
        Assert.NotNull(roundTrip);
        Assert.Equal("Host=localhost;Port=8123;Database=default", roundTrip.ConnectionString);
        Assert.False(roundTrip.DisableHealthChecks);
        Assert.Equal(5, roundTrip.HealthCheckTimeoutSeconds);
    }

    [Fact]
    public void Serialize_RichSettings_ProducesUnchangedJson()
    {
        const string expected =
            "{\"endpoint\":\"http://localhost:8123\",\"timeoutSeconds\":30,\"ratio\":0.75,\"retry\":true,\"notes\":null,\"headers\":{\"X-Test\":\"1\"}}";

        var settings = new RichSettings();
        var json = JsonSerializer.Serialize(settings);

        Assert.Equal(expected, json);

        var roundTrip = JsonSerializer.Deserialize<RichSettings>(json);
        Assert.NotNull(roundTrip);
        Assert.Equal("http://localhost:8123", roundTrip.Endpoint);
        Assert.Equal(30, roundTrip.TimeoutSeconds);
        Assert.Equal(0.75m, roundTrip.Ratio);
        Assert.True(roundTrip.Retry);
        Assert.Null(roundTrip.Notes);
        Assert.Equal("1", roundTrip.Headers["X-Test"]);
        Assert.Equal("hidden", roundTrip.Secret);
    }

    [Fact]
    public void Deserialize_UnknownProperties_AreIgnored()
    {
        const string json =
            "{\"connectionString\":\"Host=localhost;Port=8123;Database=default\",\"disableHealthChecks\":true,\"healthCheckTimeoutSeconds\":5,\"unexpected\":{\"nested\":true}}";

        var settings = JsonSerializer.Deserialize<GoldenSettings>(json);

        Assert.NotNull(settings);
        Assert.Equal("Host=localhost;Port=8123;Database=default", settings.ConnectionString);
        Assert.True(settings.DisableHealthChecks);
        Assert.Equal(5, settings.HealthCheckTimeoutSeconds);
    }

    [Fact]
    public void Serialize_ClickHouseClientSettings_ProducesUnchangedJson()
    {
        var settings = new ClickHouseClientSettings
        {
            ConnectionString = "Host=localhost;Port=8123;Database=default",
            DisableHealthChecks = false,
            DisableTracing = false,
            DisableMetrics = true,
        };

        const string expected =
            "{\"ConnectionString\":\"Host=localhost;Port=8123;Database=default\",\"DisableHealthChecks\":false,\"DisableTracing\":false,\"DisableMetrics\":true,\"HealthCheckTimeout\":null}";

        var json = JsonSerializer.Serialize(settings);
        Assert.Equal(expected, json);

        var roundTrip = JsonSerializer.Deserialize<ClickHouseClientSettings>(json);
        Assert.NotNull(roundTrip);
        Assert.Equal(settings.ConnectionString, roundTrip!.ConnectionString);
        Assert.False(roundTrip.DisableHealthChecks);
        Assert.False(roundTrip.DisableTracing);
        Assert.True(roundTrip.DisableMetrics);
        Assert.Null(roundTrip.HealthCheckTimeout);
    }
}
