# System.Text.Json 10.0.16 security fix

## Problem

The libraries target `net8.0;net9.0;net10.0` and received `System.Text.Json` transitively from
several dependencies:

- `Aspire.Hosting 13.5.3` → `System.Text.Json 10.0.11` (and `Microsoft.Extensions.* 10.0.11`)
- `ClickHouse.Driver 1.4.0` → `System.Text.Json 10.0.5` (for `net8.0`/`net9.0`)
- `Microsoft.Extensions.AI.Abstractions 10.5.2` → `System.Text.Json 10.0.6`

The resolved versions **10.0.0 – 10.0.15** are affected by two High-severity advisories fixed in
**10.0.16**:

| Advisory | CVE | CWE | Description |
|---|---|---|---|
| `GHSA-mr7c-36pq-2g89` | CVE-2026-136570 | CWE-770 | Unbounded caching of unmatched JSON property names in `JsonTypeInfo`, enum-name sets and `JsonDocument` duplicate sets; long unknown property names from untrusted JSON can exhaust memory. 10.0.16 stops caching names longer than 256 characters. |
| `GHSA-jhxf-6qff-p2jg` | CVE-2026-128145 | CWE-407 | Crafted JSON/CBOR can consume disproportionate CPU during validation. 10.0.16 adds `CborReader` default `MaxDepth` 64 and removes disproportionate map-key revalidation; JSON keeps the default `MaxDepth` 64 guard. |

Libraries, tests and the `ClickHouseEndToEnd.AppHost` / `ClickHouseEndToEnd.ApiService` examples
(targeting `net9.0`) were affected. NuGet Audit flagged the packages during restore.

## Resolution

`Directory.Packages.props`:

- enabled centralized transitive pinning:
  `<CentralPackageTransitivePinningEnabled>true</CentralPackageTransitivePinningEnabled>`;
- added the central version `<PackageVersion Include="System.Text.Json" Version="10.0.16" />`.

The examples disable Central Package Management (`examples/Directory.Build.props` sets
`ManagePackageVersionsCentrally=false`), so `ClickHouseEndToEnd.AppHost.csproj` and
`ClickHouseEndToEnd.ApiService.csproj` received an explicit reference:

```xml
<PackageReference Include="System.Text.Json" Version="10.0.16" />
```

All `project.assets.json` files resolve `System.Text.Json` to **10.0.16**.

Other advisories in this repo (for example `Aspire.Hosting 13.5.3`, `MessagePack 2.5.302`,
`Aspire.Dashboard.Sdk.*`, `SSH.NET 2024.2.0` in tests) are outside the scope of this fix; because
the repo sets `TreatWarningsAsErrors=true`, building and testing the fix requires
`-p:NuGetAudit=false`.

## Tests

### Unit tests

- `tests/Aspire.ClickHouse.Driver.Tests/Security/SystemTextJsonSecurityTests.cs` — verifies that
  unknown property names longer than 256 characters are not cached (`_utf8PropertyCache` size
  unchanged) while short unknown names still are, and that JSON deeper than 64 levels is rejected
  quickly.
- `tests/Aspire.ClickHouse.Driver.Tests/Serialization/JsonSerializationCompatibilityTests.cs` —
  golden JSON serialization/deserialization compatibility tests for the settings models (`decimal`,
  nullable, dictionary, `[JsonIgnore]`, unknown properties ignored).
- Models in `Security/Models/` and `Serialization/Models/`.

### End-to-end tests

`tests/Aspire.ClickHouse.Driver.Tests/Integration/` uses the real ClickHouse container through the
Aspire `ClickHouseDataSource`:

- `Security/SystemTextJsonE2ESecurityTests.cs` — round-trips JSON payloads through ClickHouse and
  System.Text.Json: a 1000-character unknown property name read back from the server is not cached,
  and an over-deep payload is rejected quickly.
- `Serialization/JsonSerializationE2ECompatibilityTests.cs` — serializes the golden settings JSON,
  round-trips it through ClickHouse, and verifies the stored JSON and deserialized values are
  unchanged byte-for-byte.
- Models in `Integration/Security/Models/` and `Integration/Serialization/Models/`.

Results (net9.0, `-p:NuGetAudit=false`): new end-to-end tests **3/3 passed**. Existing
`Aspire.ClickHouse.Driver.Tests` suite passed (56 passed / 5 skipped / 0 failed including the
invariant-culture guard).

## References

- GitHub Security Advisory [GHSA-mr7c-36pq-2g89](https://github.com/advisories/GHSA-mr7c-36pq-2g89) / [CVE-2026-136570](https://nvd.nist.gov/vuln/detail/CVE-2026-136570)
- GitHub Security Advisory [GHSA-jhxf-6qff-p2jg](https://github.com/advisories/GHSA-jhxf-6qff-p2jg) / [CVE-2026-128145](https://nvd.nist.gov/vuln/detail/CVE-2026-128145)

## Branch

- `fix/system-text-json-10.0.16`
