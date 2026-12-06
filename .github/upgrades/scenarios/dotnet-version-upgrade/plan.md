# .NET 10 Upgrade Plan

## Upgrade Options

| Option | Selected | Why |
|--------|----------|-----|
| Upgrade Strategy | Top-Down | The six-project solution has a deep shared-library dependency chain and compatibility work across the MVC application and its dependencies. |
| Package Management | Per-Project (defer CPM to post-migration) | The user requested package versions remain in each project's .csproj. |
| Unsupported Packages | Resolve Inline | The assessment found incompatible package references, with known framework replacements and a small set needing inline investigation. |
| Unsupported API Handling | Fix Inline | The assessment found 12 source-incompatible APIs and one behavioral change, with no binary-incompatible APIs. |
| Test Coverage | Skip | Generated baseline tests were not selected; run the existing test project after migration. |

### Selected Strategy
**Top-Down (Application-First)** — Applications upgraded first; shared libraries stay on their current modern TFM until consolidation.
**Rationale**: Security remediation and the end-of-support .NET 6 target make the MVC application the priority. Since all projects already target modern .NET, keep libraries on their current target until consolidation rather than adding unnecessary multi-targeting.

### Project Classification and Dependencies

- **Application**: Clinique2000_MVC.
- **Test project**: Clinique2000_TestsUnitaires; upgrade alongside MVC.
- **Libraries**: Clinique2000_Utility, Clinique2000_Core, Clinique2000_DataAccess, and Clinique2000_Services.
- **Dependency order**: Utility → Core → DataAccess → Services → MVC; TestsUnitaires references MVC and the libraries.
- **Phase 2 trigger**: Begin library consolidation only after MVC and its test project target .NET 10.

## Phase 1 — Application Upgrade

### 01-sdk-prerequisites: Verify .NET 10 SDK prerequisites

Confirm the .NET 10 SDK is available and that repository SDK configuration does not pin an incompatible version. The assessment found no `global.json`; the current environment has already built the solution with SDK 10.0.404. Preserve the existing working branch and all uncommitted changes.

**Done when**: A .NET 10 SDK is available, no incompatible SDK pin blocks the solution, and no existing changes have been discarded or committed.

### 02-mvc-application: Upgrade MVC and its test project to .NET 10

Upgrade Clinique2000_MVC and Clinique2000_TestsUnitaires to `net10.0`; keep the shared libraries on `net6.0` until Phase 2. The assessment reports six source-incompatible MVC APIs and one behavioral change, while seven incompatible packages and security findings exist across the solution. Review the MVC project's framework and package findings in the assessment, investigate the legacy middleware dependency path, and assess the documented `UseExceptionHandler` behavior against the affected code. Use compatible, currently patched dependencies rather than retaining the initially supplied vulnerable targets.

**Done when**: MVC and its test project target `net10.0`, incompatible MVC dependencies and API changes are resolved, and the MVC project plus its existing tests build on the new target while shared libraries remain on `net6.0`.

## Phase 2 — Library Consolidation

### 03-foundation-libraries: Consolidate Utility and Core on .NET 10

Remove the old target from Clinique2000_Utility and Clinique2000_Core after the application has moved. The assessment found no API incidents in these projects. Review the projects' package findings for framework-supplied functionality and confirm that project references and transitive resolution remain correct.

**Done when**: Utility and Core target only `net10.0`, unnecessary framework-package references are removed or replaced, and dependent projects still restore.

### 04-data-access: Consolidate DataAccess on .NET 10

Remove the old target from Clinique2000_DataAccess and resolve its three source-incompatible API findings. Review its data-access technologies and package findings in the assessment; replace incompatible, vulnerable, or deprecated dependencies with compatible patched versions and preserve runtime data-access behavior.

**Done when**: DataAccess targets only `net10.0`, its API and package issues are resolved without vulnerable target versions, and Services and MVC continue to compile against it.

### 05-services: Consolidate Services and validate the solution

Remove the old target from Clinique2000_Services and resolve its three source-incompatible API findings, including the legacy cryptography finding. Review its external-service and mail dependencies in the assessment, replace incompatible or vulnerable packages with compatible patched versions, and retain per-project package versions during this migration.

**Done when**: Services and all other projects target only `net10.0`; `dotnet restore`, `dotnet build`, and the existing solution test suite pass; NuGet audit no longer reports the listed vulnerabilities; and the deferred CPM recommendation is recorded: once projects are SDK-style and on a single TFM, CPM can be added without migration-time VersionOverride friction. Do not create commits.
