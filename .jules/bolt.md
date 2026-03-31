## 2025-05-15 - [Character classification optimization in lexical scanner]
**Learning:** In a performance-critical lexical scanner loop, repeated character lookups using `String.IndexOf()` create a significant bottleneck ($O(N)$ lookup inside a nested loop). Precomputing a character classification table (e.g., an `int[256]` array) reduces lookup time to $O(1)$.
**Action:** Always check for character-level string lookups in tight loops and replace them with fixed-size lookup tables (e.g., `charMap[256]`) to improve scanning efficiency. Ensure bounds checks (e.g., `c < 256`) are included to avoid `IndexOutOfRangeException` for non-ASCII characters.

## 2025-05-15 - [Excluding build artifacts from commits]
**Learning:** Committing binary files and build artifacts (like `bin/` and `obj/` directories) is a major violation of repository hygiene and makes pull requests messy.
**Action:** Always use `rm -rf` to delete `bin/`, `obj/`, and any temporary benchmarking files (e.g., custom `.csproj`, large test inputs) before requesting a code review or submitting changes.
