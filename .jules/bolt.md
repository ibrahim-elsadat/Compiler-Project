## 2025-06-09 - Repository Hygiene and Build Artifacts

**Learning:** When using temporary SDK-style project files (`.csproj`) to build and run legacy C# projects in this sandbox, `dotnet build` and `dotnet run` generate significant artifacts in `bin/` and `obj/` directories. These must be manually cleaned up before submission to avoid polluting the PR with binaries.

**Action:** Always include a cleanup step in the plan to remove `bin/`, `obj/`, and any temporary benchmark or verification files before calling `submit`.
