# Expert Export v1.0.0 — Third-Party Notices

Updated: 2026-12-16
Status: source dependency inventory for the v1.0.0 candidate
Release readiness: **V1_RELEASE_READY = FALSE**

This document applies to the v1.0.0 source candidate. The authoritative machine-readable inventory is [SBOM-v1.0.0.cdx.json](SBOM-v1.0.0.cdx.json). The corresponding license texts are in [Third-Party-Licenses-v1.0.0.txt](Third-Party-Licenses-v1.0.0.txt).

## Inventory method

- Package names, resolved versions, target frameworks and SHA-512 package hashes come from the committed `packages.lock.json` files.
- License expressions and project URLs come from the locally restored NuGet `.nuspec` metadata.
- Four legacy `System.*` packages expose only `licenseUrl`; their reviewed MIT mapping is retained from the v0.6.0 notices.
- Test-only dependencies are present in the SBOM for reproducibility but are not application runtime components.
- Autodesk Inventor interop and `stdole` are Inventor/Windows references and are not redistributed as Expert Export NuGet dependencies.

## Runtime package inventory

| Package | Version | License | Role |
|---|---:|---|---|
| CommunityToolkit.Mvvm | 8.3.2 | MIT | MVVM helpers |
| Microsoft.Bcl.AsyncInterfaces | 8.0.0 | MIT | Transitive .NET support |
| Microsoft.Data.Sqlite | 10.0.12 | MIT | Managed SQLite data access |
| Microsoft.Data.Sqlite.Core | 10.0.12 | MIT | Managed SQLite data access |
| Newtonsoft.Json | 13.0.3 | MIT | JSON serialization |
| SQLitePCLRaw.bundle_e_sqlite3 | 2.1.12 | Apache-2.0 | SQLite provider/native support |
| SQLitePCLRaw.core | 2.1.12 | Apache-2.0 | SQLite provider/native support |
| SQLitePCLRaw.lib.e_sqlite3 | 2.1.12 | Apache-2.0 | SQLite provider/native support |
| SQLitePCLRaw.provider.dynamic_cdecl | 2.1.12 | Apache-2.0 | SQLite provider/native support |
| SQLitePCLRaw.provider.e_sqlite3 | 2.1.12 | Apache-2.0 | SQLite provider/native support |
| System.Buffers | 4.4.0 | MIT | Transitive .NET support |
| System.Buffers | 4.5.1 | MIT | Transitive .NET support |
| System.ComponentModel.Annotations | 5.0.0 | MIT | Transitive .NET support |
| System.Memory | 4.5.3 | MIT | Transitive .NET support |
| System.Memory | 4.5.5 | MIT | Transitive .NET support |
| System.Numerics.Vectors | 4.4.0 | MIT | Transitive .NET support |
| System.Numerics.Vectors | 4.5.0 | MIT | Transitive .NET support |
| System.Runtime.CompilerServices.Unsafe | 4.5.2 | MIT | Transitive .NET support |
| System.Runtime.CompilerServices.Unsafe | 6.0.0 | MIT | Transitive .NET support |
| System.Threading.Tasks.Extensions | 4.5.4 | MIT | Transitive .NET support |

## Native SQLite payload

`SQLitePCLRaw.lib.e_sqlite3` supplies the native SQLite library used by Microsoft.Data.Sqlite. SQLite itself is public domain; the SQLitePCLRaw managed packages are Apache-2.0. The final distributed native binary version and SHA256 must be rechecked against the frozen release artifact.

## Distribution boundary

The SBOM proves the source lock-file inventory. It does not prove which files are present in a future installer or release ZIP. At code freeze, regenerate the SBOM, inventory the actual release files, compare them with this list and refresh distributed-binary hashes in the release evidence. No EXE or MSI is included in the source handoff.

## Historical notices

[Third-Party-Notices.md](Third-Party-Notices.md) remains the historical v0.6.0 distributed-binary record. Its binary hashes must not be represented as v1.0.0 artifact hashes.

## Review result

- CycloneDX format: **1.5**.
- Runtime package coverage: **PASS** against the current lock files.
- License metadata coverage: **PASS**; no `NOASSERTION` components.
- Test-only components: recorded separately in the SBOM.
- Final artifact inventory and native binary hash refresh: **PENDING** at code freeze.
- This notices review is not legal advice and does not approve publication or Autodesk submission.
