# Projects Relationship Graph

[← Back to the assessment index](../assessment.md)

Legend:
📦 SDK-style project
⚙️ Classic project

```mermaid
flowchart LR
    P1["<b>📦&nbsp;Clinique2000_MVC.csproj</b><br/><small>net6.0</small>"]
    P2["<b>📦&nbsp;Clinique2000_Core.csproj</b><br/><small>net6.0</small>"]
    P3["<b>📦&nbsp;Clinique2000_DataAccess.csproj</b><br/><small>net6.0</small>"]
    P4["<b>📦&nbsp;Clinique2000_Services.csproj</b><br/><small>net6.0</small>"]
    P5["<b>📦&nbsp;Clinique2000_Utility.csproj</b><br/><small>net6.0</small>"]
    P6["<b>📦&nbsp;Clinique2000_TestsUnitaires.csproj</b><br/><small>net6.0</small>"]
    P1 --> P2
    P1 --> P3
    P1 --> P4
    P1 --> P5
    P2 --> P5
    P3 --> P2
    P3 --> P5
    P4 --> P2
    P4 --> P3
    P4 --> P5
    P6 --> P2
    P6 --> P3
    P6 --> P1
    P6 --> P4
    P6 --> P5
    click P1 "projects/Clinique2000_MVC.md"
    click P2 "projects/Clinique2000_Core.md"
    click P3 "projects/Clinique2000_DataAccess.md"
    click P4 "projects/Clinique2000_Services.md"
    click P5 "projects/Clinique2000_Utility.md"
    click P6 "projects/Clinique2000_TestsUnitaires.md"

```

