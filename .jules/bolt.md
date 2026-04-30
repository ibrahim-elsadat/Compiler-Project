## 2025-05-14 - Scanner Optimization
**Learning:** O(1) character class identification via lookup table and `TryGetValue` for keywords significantly reduce scanning overhead.
**Action:** Always prefer array lookups for character classification and `TryGetValue` for repeated dictionary accesses.

## 2025-05-14 - Benchmarking in Sandbox
**Learning:** Large external test files for benchmarking can lead to repository bloat.
**Action:** Use an internal loop in the code when `--benchmark` is provided to repeat the workload without needing massive input files.

## 2025-05-14 - Repository Hygiene
**Learning:** Building with modern .NET SDKs in the sandbox generates `bin/`, `obj/`, and `.vs/` folders that aren't in `.gitignore`.
**Action:** Add a comprehensive `.gitignore` and ensure these directories are deleted before submission.
