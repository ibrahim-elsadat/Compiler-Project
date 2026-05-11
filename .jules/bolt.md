## 2026-05-11 - [Repository Hygiene]
**Learning:** Modern .NET SDKs generate 'bin/' and 'obj/' directories in the project root. These must be explicitly excluded from commits via '.gitignore' to avoid polluting the repository with build artifacts.
**Action:** Always verify '.gitignore' exists and includes '[Bb]in/' and '[Oo]bj/' before submitting changes in a .NET environment.

## 2026-05-11 - [Lexical Scanner Optimization]
**Learning:** Replacing O(N) string 'IndexOf' searches and redundant dictionary 'ContainsKey' checks with O(1) character lookup tables and 'TryGetValue' significantly improves scanner performance (measured ~34% speedup).
**Action:** Use precomputed lookup tables for character classification in performance-critical loops.
