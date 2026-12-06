# Projects and dependencies analysis

This document provides a comprehensive overview of the projects and their dependencies in the context of upgrading to .NETCoreApp,Version=v10.0.

Detailed findings live alongside this file in `assessment/`. This page is the index: read it first, then open only the documents you need.

## Table of Contents

- [Executive Summary](#executive-summary)
  - [Highlevel Metrics](#highlevel-metrics)
  - [Projects Compatibility](#projects-compatibility)
  - [Package Compatibility](#package-compatibility)
  - [API Compatibility](#api-compatibility)
- [Top API Migration Challenges](#top-api-migration-challenges)
  - [Technologies and Features](#technologies-and-features)
  - [Most Frequent API Issues](#most-frequent-api-issues)
- [Detailed Reports](#detailed-reports)
  - [Projects Relationship Graph](assessment/project-graph.md)
  - [Aggregate NuGet packages details](assessment/nuget/aggregate-packages.md)
  - [Most Frequent API Issues (complete list)](assessment/api-issues/most-frequent-api-issues.md)
  - [Project Details](#project-details)

## Executive Summary

### Highlevel Metrics

| Metric | Count | Status |
| :--- | :---: | :--- |
| Total Projects | 6 | All require upgrade |
| Total NuGet Packages | 393 | 28 need upgrade |
| Total Code Files | 209 |  |
| Total Code Files with Incidents | 10 |  |
| Total Lines of Code | 33038 |  |
| Total Number of Issues | 86 |  |
| Proposed Target Framework | net10.0 |  |
| Estimated LOC to modify | 13+ | at least 0.0% of codebase |

### Projects Compatibility

| Project | Target Framework | Difficulty | Test Coverage | Package Issues | API Issues | Binding Issues | Est. LOC Impact | Description |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: | :---: | :--- |
| [Clinique2000_Core\Clinique2000_Core.csproj](assessment/projects/Clinique2000_Core.md) | net6.0 | 🟢 Low | — | 3 | 0 | 0 |  | ClassLibrary, Sdk Style = True |
| [Clinique2000_DataAccess\Clinique2000_DataAccess.csproj](assessment/projects/Clinique2000_DataAccess.md) | net6.0 | 🟢 Low | 🧪 Recommended | 20 | 3 | 0 | 3+ | ClassLibrary, Sdk Style = True |
| [Clinique2000_MVC\Clinique2000_MVC.csproj](assessment/projects/Clinique2000_MVC.md) | net6.0 | 🟢 Low | 🧪 Recommended | 28 | 7 | 0 | 7+ | AspNetCore, Sdk Style = True |
| [Clinique2000_Services\Clinique2000_Services.csproj](assessment/projects/Clinique2000_Services.md) | net6.0 | 🟢 Low | 🧪 Recommended | 13 | 3 | 0 | 3+ | ClassLibrary, Sdk Style = True |
| [Clinique2000_TestsUnitaires\Clinique2000_TestsUnitaires.csproj](assessment/projects/Clinique2000_TestsUnitaires.md) | net6.0 | 🟢 Low | — | 1 | 0 | 0 |  | DotNetCoreApp, Sdk Style = True |
| [Clinique2000_Utility\Clinique2000_Utility.csproj](assessment/projects/Clinique2000_Utility.md) | net6.0 | 🟢 Low | — | 2 | 0 | 0 |  | ClassLibrary, Sdk Style = True |

🧪 **Test Coverage** — projects risky enough to add behavior-locking tests before upgrading, to catch regressions the upgrade may introduce. Requires the **dotnet-test** plugin.

### Package Compatibility

| Status | Count | Percentage |
| :--- | :---: | :---: |
| ✅ Compatible | 365 | 92.9% |
| ⚠️ Incompatible | 7 | 1.8% |
| 🔄 Upgrade Recommended | 21 | 5.3% |
| ***Total NuGet Packages*** | ***393*** | ***100%*** |

### API Compatibility

| Category | Count | Impact |
| :--- | :---: | :--- |
| 🔴 Binary Incompatible | 0 | High - Require code changes |
| 🟡 Source Incompatible | 12 | Medium - Needs re-compilation and potential conflicting API error fixing |
| 🔵 Behavioral change | 1 | Low - Behavioral changes that may require testing at runtime |
| ✅ Compatible | 32381 |  |
| ***Total APIs Analyzed*** | ***32394*** |  |

## Top API Migration Challenges

### Technologies and Features

| Technology | Issues | Percentage | Migration Path |
| :--- | :---: | :---: | :--- |
| Legacy Cryptography | 1 | 7.7% | Obsolete or insecure cryptographic algorithms that have been deprecated for security reasons. These algorithms are no longer considered secure by modern standards. Migrate to modern cryptographic APIs using secure algorithms. |

### Most Frequent API Issues

| API | Count | Percentage | Category |
| :--- | :---: | :---: | :--- |
| M:Microsoft.AspNetCore.Identity.EntityFrameworkCore.IdentityDbContext.#ctor(Microsoft.EntityFrameworkCore.DbContextOptions) | 2 | 15.4% | Source Incompatible |
| F:Microsoft.AspNetCore.Authentication.Google.GoogleDefaults.AuthenticationScheme | 1 | 7.7% | Source Incompatible |
| M:Microsoft.AspNetCore.Builder.ExceptionHandlerExtensions.UseExceptionHandler(Microsoft.AspNetCore.Builder.IApplicationBuilder,System.String) | 1 | 7.7% | Behavioral Change |
| M:Microsoft.Extensions.DependencyInjection.GoogleExtensions.AddGoogle(Microsoft.AspNetCore.Authentication.AuthenticationBuilder,System.Action{Microsoft.AspNetCore.Authentication.Google.GoogleOptions}) | 1 | 7.7% | Source Incompatible |
| M:Microsoft.Extensions.DependencyInjection.IdentityEntityFrameworkBuilderExtensions.AddEntityFrameworkStores''1(Microsoft.AspNetCore.Identity.IdentityBuilder) | 1 | 7.7% | Source Incompatible |
| M:Microsoft.Extensions.DependencyInjection.IdentityServiceCollectionUIExtensions.AddDefaultIdentity''1(Microsoft.Extensions.DependencyInjection.IServiceCollection,System.Action{Microsoft.AspNetCore.Identity.IdentityOptions}) | 1 | 7.7% | Source Incompatible |
| T:Microsoft.AspNetCore.Authentication.Google.GoogleDefaults | 1 | 7.7% | Source Incompatible |
| T:Microsoft.AspNetCore.Identity.EntityFrameworkCore.IdentityDbContext | 1 | 7.7% | Source Incompatible |
| T:Microsoft.Extensions.DependencyInjection.GoogleExtensions | 1 | 7.7% | Source Incompatible |
| T:Microsoft.Extensions.DependencyInjection.IdentityEntityFrameworkBuilderExtensions | 1 | 7.7% | Source Incompatible |

The table above is the top 10. See [the complete list](assessment/api-issues/most-frequent-api-issues.md) for every affected API.

## Detailed Reports

- [Projects Relationship Graph](assessment/project-graph.md)
- [Aggregate NuGet packages details](assessment/nuget/aggregate-packages.md)
- [Most Frequent API Issues (complete list)](assessment/api-issues/most-frequent-api-issues.md)

### Project Details

- [Clinique2000_Core\Clinique2000_Core.csproj](assessment/projects/Clinique2000_Core.md)
- [Clinique2000_DataAccess\Clinique2000_DataAccess.csproj](assessment/projects/Clinique2000_DataAccess.md)
- [Clinique2000_MVC\Clinique2000_MVC.csproj](assessment/projects/Clinique2000_MVC.md)
- [Clinique2000_Services\Clinique2000_Services.csproj](assessment/projects/Clinique2000_Services.md)
- [Clinique2000_TestsUnitaires\Clinique2000_TestsUnitaires.csproj](assessment/projects/Clinique2000_TestsUnitaires.md)
- [Clinique2000_Utility\Clinique2000_Utility.csproj](assessment/projects/Clinique2000_Utility.md)


