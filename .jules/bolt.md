# Bolt's Journal

## 2025-05-14 - Optimized C# Lexical Scanner
**Learning:** Significant performance gains in lexical scanners can be achieved by replacing frequent string operations and dictionary lookups with precomputed O(1) lookup tables (arrays) for character classification and state transitions. Moving static data to a static constructor ensures one-time initialization.
**Action:** Always look for hot paths involving character processing or repetitive dictionary access and consider replacing them with array-based lookups or TryGetValue.

## 2025-05-14 - Repository Hygiene and PR Quality
**Learning:** PRs must be clean of build artifacts (bin/, obj/) and temporary test data. Even if performance is improved, the presence of non-source files makes the PR unfit for production.
**Action:** Always perform a thorough cleanup of temporary files and build artifacts before final submission. Use .gitignore as a guide for what to exclude.
