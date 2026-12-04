# .NET Version Upgrade Instructions

## Confirmed Parameters

- Scenario: `dotnet-version-upgrade`
- Solution: `F:\Projet\CliniqueF\Clinique_2000_E04\Clinique_2000_E04.sln`
- Scope: all projects in the solution
- Target framework: `net10.0`
- Flow mode: automatic
- Working branch: `REFACTOR_page_d_acueil` (use current branch)
- Commit strategy: do not create commits

## User Preferences

- Retarget the solution to a supported .NET version and use package versions that are currently patched, even when they differ from the initially supplied versions.
- Preserve all existing uncommitted changes.

## Upgrade Options

### Strategy
- Upgrade Strategy: Top-Down

### Project Structure
- Package Management: Per-Project (defer CPM to post-migration)

### Compatibility
- Unsupported Packages: Resolve Inline (7 incompatible packages)
- Unsupported API Handling: Fix Inline

### Reliability
- Test Coverage: Skip

## Strategy
**Selected**: Top-Down (Application-First)
**Rationale**: Security remediation and the end-of-support .NET 6 target make the MVC application upgrade the priority; upgrading it before consolidating its shared libraries enables staged validation.

### Execution Constraints
- Upgrade MVC and its test project first; keep shared libraries on `net6.0` until their consolidation tasks.
- Do not add temporary multi-targeting: all projects are already on modern .NET, so validate that the `net10.0` consumers build against the existing `net6.0` library targets.
- After all applications target `net10.0`, consolidate libraries in dependency order: Utility, Core, DataAccess, then Services.
- Validate the upgraded application during Phase 1 and run full solution restore, build, and existing tests after library consolidation.
- Preserve existing uncommitted changes and do not create commits.
