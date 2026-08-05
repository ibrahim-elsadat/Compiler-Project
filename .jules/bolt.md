# Bolt's Optimization Journal

## 2026-08-05 - Redundant Dictionary Lookups & Block-Scope Variables in C# Scanner
**Learning:** Repetitive dictionary checks (`ContainsKey` immediately followed by indexing `keywords[word]`) double the retrieval cost. Consolidating this with `TryGetValue` yields a significant performance boost in hot loops. Additionally, declaring a single variable `string tokenType` at the method-level avoids sibling-block naming conflicts and avoids C# compiler redeclaration errors.
**Action:** Always prefer `TryGetValue` inside scanner loops for single-pass lookups, and declare the `out` variable at the parent-method scope to maintain clean, error-free C# block architecture.
