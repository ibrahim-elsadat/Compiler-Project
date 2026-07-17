# Bolt's Optimization Journal

## 2025-02-18 - Process Startup & Path Matching in C# Benchmarks
**Learning:** Standard process startup overhead for `dotnet run` (approx. 0.9s in this sandbox) can heavily distort overall execution times when benchmarking small console applications. Furthermore, when benchmarking path-sensitive logic, failing to align local test file paths or working directories can cause silent or immediate `FileNotFoundException` crashes in the baseline, falsely appearing as an "extremely fast" baseline execution.
**Action:** Always verify that both baseline and optimized versions are actually loading and processing the exact same file. Write benchmark test files to the root directory or ensure the fallback logic in Program.cs handles them identically, and measure raw execution time (e.g. by subtracting process overhead or running multiple iterations within a single invocation).
