# Bolt's Journal

## Critical Learnings

## 2025-02-17 - Backslash Path Resolution on Linux Sandbox
**Learning:** When executing a C# project targeting .NET Core on a Linux sandbox, absolute-looking paths with backslashes like `A:\A\project_scanner\Compiler-Project\project_scanner\project_scanner\code.txt` do not get normalized to use forward slashes. Instead, the runtime treats the entire string including backslashes as a single literal filename in the current directory.
**Action:** To enable successful stream reading without altering the source code's hardcoded paths, create a single file in the root `/app` directory whose literal name includes the backslashes (e.g., using Python `shutil.copy` with a raw string destination), rather than creating nested subdirectories.
