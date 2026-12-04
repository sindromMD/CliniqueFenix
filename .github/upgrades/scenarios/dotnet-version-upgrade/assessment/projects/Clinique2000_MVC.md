# Clinique2000_MVC\Clinique2000_MVC.csproj

[← Back to the assessment index](../../assessment.md)

## Project Info

- **Current Target Framework:** net6.0
- **Proposed Target Framework:** net10.0
- **SDK-style**: True
- **Project Kind:** AspNetCore
- **Dependencies**: 4
- **Dependants**: 1
- **Number of Files**: 140
- **Number of Files with Incidents**: 2
- **Lines of Code**: 11752
- **Estimated LOC to modify**: 7+ (at least 0.1% of the project)

## Related Projects

**Depends on (4)** — projects this one references:

- [F:\Projet\CliniqueF\Clinique_2000_E04\Clinique2000_Core\Clinique2000_Core.csproj](../projects/Clinique2000_Core.md)
- [F:\Projet\CliniqueF\Clinique_2000_E04\Clinique2000_DataAccess\Clinique2000_DataAccess.csproj](../projects/Clinique2000_DataAccess.md)
- [F:\Projet\CliniqueF\Clinique_2000_E04\Clinique2000_Services\Clinique2000_Services.csproj](../projects/Clinique2000_Services.md)
- [F:\Projet\CliniqueF\Clinique_2000_E04\Clinique2000_Utility\Clinique2000_Utility.csproj](../projects/Clinique2000_Utility.md)

**Depended on by (1)** — projects that reference this one:

- [F:\Projet\CliniqueF\Clinique_2000_E04\Clinique2000_TestsUnitaires\Clinique2000_TestsUnitaires.csproj](../projects/Clinique2000_TestsUnitaires.md)

## Dependency Graph

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart TB
    subgraph upstream["Dependants (1)"]
        P6["<b>📦&nbsp;Clinique2000_TestsUnitaires.csproj</b><br/><small>net6.0</small>"]
        click P6 "../projects/Clinique2000_TestsUnitaires.md"
    end
    subgraph current["Clinique2000_MVC.csproj"]
        MAIN["<b>📦&nbsp;Clinique2000_MVC.csproj</b><br/><small>net6.0</small>"]
        click MAIN "../projects/Clinique2000_MVC.md"
    end
    subgraph downstream["Dependencies (4)"]
        P2["<b>📦&nbsp;Clinique2000_Core.csproj</b><br/><small>net6.0</small>"]
        P3["<b>📦&nbsp;Clinique2000_DataAccess.csproj</b><br/><small>net6.0</small>"]
        P4["<b>📦&nbsp;Clinique2000_Services.csproj</b><br/><small>net6.0</small>"]
        P5["<b>📦&nbsp;Clinique2000_Utility.csproj</b><br/><small>net6.0</small>"]
        click P2 "../projects/Clinique2000_Core.md"
        click P3 "../projects/Clinique2000_DataAccess.md"
        click P4 "../projects/Clinique2000_Services.md"
        click P5 "../projects/Clinique2000_Utility.md"
    end
    P6 --> MAIN
    MAIN --> P2
    MAIN --> P3
    MAIN --> P4
    MAIN --> P5

```

## API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 6 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 1 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 4235 |  |
| ***Total APIs Analyzed*** | ***4242*** |  |

## NuGet Package Issues

| Package | Current Version | Suggested Version | Severity | Issue |
| :--- | :---: | :---: | :---: | :--- |
| jQuery | 1.9.0 | 3.7.1 | 🔵 Optional | NuGet package contains security vulnerability |
| MessagePack | 2.5.187 | 3.1.12 | 🔵 Optional | NuGet package contains security vulnerability |
| Microsoft.AspNet.SignalR | 2.4.3 | 2.3.0 | 🔴 Mandatory | NuGet package is incompatible |
| Microsoft.AspNetCore.Authentication.Google | 6.0.25 | 10.0.15 | 🟡 Potential | NuGet package upgrade is recommended |
| Microsoft.AspNetCore.Http | 2.1.22 | — | 🔴 Mandatory | NuGet package functionality is included with framework reference |
| Microsoft.AspNetCore.Identity.EntityFrameworkCore | 6.0.25 | 10.0.15 | 🟡 Potential | NuGet package upgrade is recommended |
| Microsoft.AspNetCore.Identity.UI | 6.0.25 | 10.0.15 | 🟡 Potential | NuGet package upgrade is recommended |
| Microsoft.AspNetCore.Mvc.Core | 2.1.34 | — | 🔴 Mandatory | NuGet package functionality is included with framework reference |
| Microsoft.Data.SqlClient | 2.1.7 | — | 🔵 Optional | NuGet package is deprecated |
| Microsoft.DotNet.Scaffolding.Shared | 6.0.16 | 10.0.3 | 🟡 Potential | NuGet package upgrade is recommended |
| Microsoft.EntityFrameworkCore | 6.0.25 | 10.0.15 | 🟡 Potential | NuGet package upgrade is recommended |
| Microsoft.EntityFrameworkCore.Abstractions | 6.0.25 | 10.0.15 | 🟡 Potential | NuGet package upgrade is recommended |
| Microsoft.EntityFrameworkCore.Design | 6.0.25 | 10.0.15 | 🟡 Potential | NuGet package upgrade is recommended |
| Microsoft.EntityFrameworkCore.Proxies | 6.0.25 | 10.0.15 | 🟡 Potential | NuGet package upgrade is recommended |
| Microsoft.EntityFrameworkCore.SqlServer | 6.0.25 | 10.0.15 | 🟡 Potential | NuGet package upgrade is recommended |
| Microsoft.EntityFrameworkCore.Tools | 6.0.25 | 10.0.15 | 🟡 Potential | NuGet package upgrade is recommended |
| Microsoft.Extensions.Caching.Memory | 11.0.0-rc.3.26522.148 | 10.0.15 | 🟡 Potential | NuGet package upgrade is recommended |
| Microsoft.IdentityModel.JsonWebTokens | 6.34.0 | — | 🔵 Optional | NuGet package is deprecated |
| Microsoft.Owin | 4.1.1 | — | 🔴 Mandatory | NuGet package is incompatible |
| Microsoft.Owin | 4.1.1 | — | 🔵 Optional | NuGet package contains security vulnerability |
| Microsoft.Owin | 4.1.1 | — | 🔵 Optional | NuGet package is deprecated |
| Microsoft.VisualStudio.Web.CodeGeneration.Design | 6.0.16 | 10.0.3 | 🟡 Potential | NuGet package upgrade is recommended |
| Newtonsoft.Json | 13.0.3 | 13.0.4 | 🟡 Potential | NuGet package upgrade is recommended |
| System.Formats.Asn1 | 8.0.1 | 10.0.15 | 🟡 Potential | NuGet package upgrade is recommended |
| System.IdentityModel.Tokens.Jwt | 6.34.0 | — | 🔵 Optional | NuGet package is deprecated |
| System.Net.Http | 4.3.4 | — | 🔴 Mandatory | NuGet package functionality is included with framework reference |
| System.Text.Json | 11.0.0-rc.3.26522.148 | 10.0.15 | 🟡 Potential | NuGet package upgrade is recommended |
| System.Text.RegularExpressions | 4.3.1 | — | 🔴 Mandatory | NuGet package functionality is included with framework reference |

Every project affected by these packages, and the versions the repository settles on: [aggregate NuGet packages](../nuget/aggregate-packages.md).

