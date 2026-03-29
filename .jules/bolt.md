## 2025-05-14 - [Character Classification Optimization]
**Learning:** In performance-critical scanner loops, O(N) operations like `String.IndexOf()` for character classification can be a significant bottleneck, especially with large input files.
**Action:** Replace `String.IndexOf()` with a precomputed `int[256]` lookup table to achieve O(1) character classification.

## 2025-05-14 - [Clean Submission Hygiene]
**Learning:** Temporary build files (e.g., retargeted `.csproj` for local execution), large benchmark inputs, and execution logs can easily clutter the workspace and lead to poor code review feedback if not meticulously cleaned before submission.
**Action:** Always perform a thorough cleanup of the workspace, including deleting all generated files (`bin/`, `obj/`, `.log`, etc.) before completing a task.
