# Clinique2000_Core\Clinique2000_Core.csproj

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** net6.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 1
- **Dependants**: 4
- **Number of Files**: 27
- **Number of Files with Incidents**: 1
- **Lines of Code**: 1073
- **Estimated LOC to modify**: 0+ (at least 0.0% of the project)

## Related Projects

**Depends on (1)** — projects this one references:

- [F:\Projet\CliniqueF\Clinique_2000_E04\Clinique2000_Utility\Clinique2000_Utility.csproj](../projects/Clinique2000_Utility.md)

**Depended on by (4)** — projects that reference this one:

- [F:\Projet\CliniqueF\Clinique_2000_E04\Clinique2000_DataAccess\Clinique2000_DataAccess.csproj](../projects/Clinique2000_DataAccess.md)
- [F:\Projet\CliniqueF\Clinique_2000_E04\Clinique2000_MVC\Clinique2000_MVC.csproj](../projects/Clinique2000_MVC.md)
- [F:\Projet\CliniqueF\Clinique_2000_E04\Clinique2000_Services\Clinique2000_Services.csproj](../projects/Clinique2000_Services.md)
- [F:\Projet\CliniqueF\Clinique_2000_E04\Clinique2000_TestsUnitaires\Clinique2000_TestsUnitaires.csproj](../projects/Clinique2000_TestsUnitaires.md)

## Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (4)"]
        P1["<b>📦&nbsp;Clinique2000_MVC.csproj</b><br/><small>net6.0</small>"]
        P3["<b>📦&nbsp;Clinique2000_DataAccess.csproj</b><br/><small>net6.0</small>"]
        P4["<b>📦&nbsp;Clinique2000_Services.csproj</b><br/><small>net6.0</small>"]
        P6["<b>📦&nbsp;Clinique2000_TestsUnitaires.csproj</b><br/><small>net6.0</small>"]
        click P1 "../projects/Clinique2000_MVC.md"
        click P3 "../projects/Clinique2000_DataAccess.md"
        click P4 "../projects/Clinique2000_Services.md"
        click P6 "../projects/Clinique2000_TestsUnitaires.md"
    end
    subgraph current["Clinique2000_Core.csproj"]
        MAIN["<b>📦&nbsp;Clinique2000_Core.csproj</b><br/><small>net6.0</small>"]
        click MAIN "../projects/Clinique2000_Core.md"
    end
    subgraph downstream["Dependencies (1)"]
        P5["<b>📦&nbsp;Clinique2000_Utility.csproj</b><br/><small>net6.0</small>"]
        click P5 "../projects/Clinique2000_Utility.md"
    end
    P1 --> MAIN
    P3 --> MAIN
    P4 --> MAIN
    P6 --> MAIN
    MAIN --> P5

```

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 1284 |  |
| ***Total APIs Analyzed*** | ***1284*** |  |

## NuGet Package Issues

| Package | Current Version | Suggested Version | Severity | Issue |
| :--- | :---: | :---: | :---: | :--- |
| Microsoft.AspNetCore.Authentication.Google | 6.0.25 | 10.0.15 | 🟡 Potential | NuGet package upgrade is recommended |
| Newtonsoft.Json | 13.0.3 | 13.0.4 | 🟡 Potential | NuGet package upgrade is recommended |
| System.Text.Encodings.Web | 4.5.1 | 10.0.15 | 🟡 Potential | NuGet package upgrade is recommended |

Every project affected by these packages, and the versions the repository settles on: [aggregate NuGet packages](../nuget/aggregate-packages.md).

