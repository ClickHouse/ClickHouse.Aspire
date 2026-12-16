// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Text.Json;
using Aspire.ClickHouse.Driver.Tests.Serialization.Models;
using Aspire.TestUtilities;
using ClickHouse.Driver.ADO;
using ClickHouse.Driver.ADO.Parameters;
using ClickHouse.Driver.Utility;
using Microsoft.DotNet.XUnitExtensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace Aspire.ClickHouse.Driver.Tests.Integration.Serialization;

/// <summary>
/// End-to-end golden compatibility test: the same settings JSON must be serialized and deserialized
/// unchanged after a round-trip through a real ClickHouse container via the Aspire data source.
/// </summary>
public sealed class JsonSerializationE2ECompatibilityTests : IClassFixture<ClickHouseContainerFixture>
{
    private const string ExpectedGoldenJson =
        "{\"connectionString\":\"Host=localhost;Port=8123;Database=default\",\"disableHealthChecks\":false,\"healthCheckTimeoutSeconds\":5}";

    private readonly ClickHouseContainerFixture _containerFixture;

    public JsonSerializationE2ECompatibilityTests(ClickHouseContainerFixture containerFixture)
    {
        _containerFixture = containerFixture;
    }

    [ConditionalFact]
    [RequiresFeature(TestFeature.Docker)]
    public async Task SettingsJson_RoundtripThroughClickHouse_PreservesGoldenPayload()
    {
        var json = JsonSerializer.Serialize(new GoldenSettings());
        Assert.Equal(ExpectedGoldenJson, json);

        using var host = CreateHost();
        var client = host.Services.GetRequiredService<ClickHouseDataSource>().GetClient();
        var table = $"e2e_stj_golden_{Guid.NewGuid():N}";

        try
        {
            await client.ExecuteNonQueryAsync($"CREATE TABLE {table} (id UInt32, data String) ENGINE = Memory");

            var insertParameters = new ClickHouseParameterCollection();
            insertParameters.AddParameter("payload", json);
            await client.ExecuteNonQueryAsync($"INSERT INTO {table} (id, data) VALUES (1, {{payload:String}})", insertParameters);

            var storedJson = (string)await client.ExecuteScalarAsync($"SELECT data FROM {table} LIMIT 1");
            Assert.Equal(ExpectedGoldenJson, storedJson);

            var roundTrip = JsonSerializer.Deserialize<GoldenSettings>(storedJson);
            Assert.NotNull(roundTrip);
            Assert.Equal("Host=localhost;Port=8123;Database=default", roundTrip!.ConnectionString);
            Assert.False(roundTrip.DisableHealthChecks);
            Assert.Equal(5, roundTrip.HealthCheckTimeoutSeconds);
        }
        finally
        {
            await client.ExecuteNonQueryAsync($"DROP TABLE IF EXISTS {table}");
        }
    }

    private IHost CreateHost()
    {
        var builder = Host.CreateEmptyApplicationBuilder(null);
        builder.Configuration.AddInMemoryCollection([
            new KeyValuePair<string, string?>("ConnectionStrings:clickhouse", _containerFixture.GetConnectionString()),
        ]);
        builder.AddClickHouseDataSource("clickhouse");
        return builder.Build();
    }
}
