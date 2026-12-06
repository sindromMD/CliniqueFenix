# Clinique2000_Services\Clinique2000_Services.csproj

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** net6.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** ClassLibrary
- **Dependencies**: 3
- **Dependants**: 2
- **Number of Files**: 43
- **Number of Files with Incidents**: 3
- **Lines of Code**: 4423
- **Estimated LOC to modify**: 3+ (at least 0.1% of the project)

## Related Projects

**Depends on (3)** — projects this one references:

- [F:\Projet\CliniqueF\Clinique_2000_E04\Clinique2000_Core\Clinique2000_Core.csproj](../projects/Clinique2000_Core.md)
- [F:\Projet\CliniqueF\Clinique_2000_E04\Clinique2000_DataAccess\Clinique2000_DataAccess.csproj](../projects/Clinique2000_DataAccess.md)
- [F:\Projet\CliniqueF\Clinique_2000_E04\Clinique2000_Utility\Clinique2000_Utility.csproj](../projects/Clinique2000_Utility.md)

**Depended on by (2)** — projects that reference this one:

- [F:\Projet\CliniqueF\Clinique_2000_E04\Clinique2000_MVC\Clinique2000_MVC.csproj](../projects/Clinique2000_MVC.md)
- [F:\Projet\CliniqueF\Clinique_2000_E04\Clinique2000_TestsUnitaires\Clinique2000_TestsUnitaires.csproj](../projects/Clinique2000_TestsUnitaires.md)

## Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (2)"]
        P1["<b>📦&nbsp;Clinique2000_MVC.csproj</b><br/><small>net6.0</small>"]
        P6["<b>📦&nbsp;Clinique2000_TestsUnitaires.csproj</b><br/><small>net6.0</small>"]
        click P1 "../projects/Clinique2000_MVC.md"
        click P6 "../projects/Clinique2000_TestsUnitaires.md"
    end
    subgraph current["Clinique2000_Services.csproj"]
        MAIN["<b>📦&nbsp;Clinique2000_Services.csproj</b><br/><small>net6.0</small>"]
        click MAIN "../projects/Clinique2000_Services.md"
    end
    subgraph downstream["Dependencies (3)"]
        P2["<b>📦&nbsp;Clinique2000_Core.csproj</b><br/><small>net6.0</small>"]
        P3["<b>📦&nbsp;Clinique2000_DataAccess.csproj</b><br/><small>net6.0</small>"]
        P5["<b>📦&nbsp;Clinique2000_Utility.csproj</b><br/><small>net6.0</small>"]
        click P2 "../projects/Clinique2000_Core.md"
        click P3 "../projects/Clinique2000_DataAccess.md"
        click P5 "../projects/Clinique2000_Utility.md"
    end
    P1 --> MAIN
    P6 --> MAIN
    MAIN --> P2
    MAIN --> P3
    MAIN --> P5

```

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 3 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 0 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 3701 |  |
| ***Total APIs Analyzed*** | ***3704*** |  |

## NuGet Package Issues

| Package | Current Version | Suggested Version | Severity | Issue |
| :--- | :---: | :---: | :---: | :--- |
| ClickSendV3API | 5.0.72 | 5.0.85 | 🔴 Mandatory | NuGet package is incompatible |
| MessagePack | 2.5.187 | 3.1.12 | 🔵 Optional | NuGet package contains security vulnerability |
| Microsoft.AspNetCore.Authentication.Google | 6.0.25 | 10.0.15 | 🟡 Potential | NuGet package upgrade is recommended |
| Microsoft.Data.SqlClient | 2.1.7 | — | 🔵 Optional | NuGet package is deprecated |
| Microsoft.Extensions.Caching.Memory | 11.0.0-rc.3.26522.148 | 10.0.15 | 🟡 Potential | NuGet package upgrade is recommended |
| Microsoft.Extensions.Hosting | 6.0.1 | 10.0.15 | 🟡 Potential | NuGet package upgrade is recommended |
| Microsoft.IdentityModel.JsonWebTokens | 6.34.0 | — | 🔵 Optional | NuGet package is deprecated |
| Newtonsoft.Json | 13.0.3 | 13.0.4 | 🟡 Potential | NuGet package upgrade is recommended |
| System.Formats.Asn1 | 8.0.1 | 10.0.15 | 🟡 Potential | NuGet package upgrade is recommended |
| System.IdentityModel.Tokens.Jwt | 6.34.0 | — | 🔵 Optional | NuGet package is deprecated |
| System.Net.Http | 4.3.4 | — | 🔴 Mandatory | NuGet package functionality is included with framework reference |
| System.Text.Json | 11.0.0-rc.3.26522.148 | 10.0.15 | 🟡 Potential | NuGet package upgrade is recommended |
| System.Text.RegularExpressions | 4.3.1 | — | 🔴 Mandatory | NuGet package functionality is included with framework reference |

Every project affected by these packages, and the versions the repository settles on: [aggregate NuGet packages](../nuget/aggregate-packages.md).

## Project Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |
| Legacy Cryptography | 1 | 33.3% | Obsolete or insecure cryptographic algorithms that have been deprecated for security reasons. These algorithms are no longer considered secure by modern standards. Migrate to modern cryptographic APIs using secure algorithms. |

