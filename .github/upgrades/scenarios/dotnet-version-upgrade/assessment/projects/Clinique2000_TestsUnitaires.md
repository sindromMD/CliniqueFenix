# Clinique2000_TestsUnitaires\Clinique2000_TestsUnitaires.csproj

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** net6.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** DotNetCoreApp
- **Dependencies**: 5
- **Dependants**: 0
- **Number of Files**: 21
- **Number of Files with Incidents**: 1
- **Lines of Code**: 5568
- **Estimated LOC to modify**: 0+ (at least 0.0% of the project)

## Related Projects

**Depends on (5)** — projects this one references:

- [F:\Projet\CliniqueF\Clinique_2000_E04\Clinique2000_Core\Clinique2000_Core.csproj](../projects/Clinique2000_Core.md)
- [F:\Projet\CliniqueF\Clinique_2000_E04\Clinique2000_DataAccess\Clinique2000_DataAccess.csproj](../projects/Clinique2000_DataAccess.md)
- [F:\Projet\CliniqueF\Clinique_2000_E04\Clinique2000_MVC\Clinique2000_MVC.csproj](../projects/Clinique2000_MVC.md)
- [F:\Projet\CliniqueF\Clinique_2000_E04\Clinique2000_Services\Clinique2000_Services.csproj](../projects/Clinique2000_Services.md)
- [F:\Projet\CliniqueF\Clinique_2000_E04\Clinique2000_Utility\Clinique2000_Utility.csproj](../projects/Clinique2000_Utility.md)

## Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph current["Clinique2000_TestsUnitaires.csproj"]
        MAIN["<b>📦&nbsp;Clinique2000_TestsUnitaires.csproj</b><br/><small>net6.0</small>"]
        click MAIN "../projects/Clinique2000_TestsUnitaires.md"
    end
    subgraph downstream["Dependencies (5)"]
        P2["<b>📦&nbsp;Clinique2000_Core.csproj</b><br/><small>net6.0</small>"]
        P3["<b>📦&nbsp;Clinique2000_DataAccess.csproj</b><br/><small>net6.0</small>"]
        P1["<b>📦&nbsp;Clinique2000_MVC.csproj</b><br/><small>net6.0</small>"]
        P4["<b>📦&nbsp;Clinique2000_Services.csproj</b><br/><small>net6.0</small>"]
        P5["<b>📦&nbsp;Clinique2000_Utility.csproj</b><br/><small>net6.0</small>"]
        click P2 "../projects/Clinique2000_Core.md"
        click P3 "../projects/Clinique2000_DataAccess.md"
        click P1 "../projects/Clinique2000_MVC.md"
        click P4 "../projects/Clinique2000_Services.md"
        click P5 "../projects/Clinique2000_Utility.md"
    end
    MAIN --> P2
    MAIN --> P3
    MAIN --> P1
    MAIN --> P4
    MAIN --> P5

```

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 0 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 6624 |  |
| ***Total APIs Analyzed*** | ***6624*** |  |

## NuGet Package Issues

| Package | Current Version | Suggested Version | Severity | Issue |
| :--- | :---: | :---: | :---: | :--- |
| xunit | 2.4.2 | — | 🔵 Optional | NuGet package is deprecated |

Every project affected by these packages, and the versions the repository settles on: [aggregate NuGet packages](../nuget/aggregate-packages.md).

