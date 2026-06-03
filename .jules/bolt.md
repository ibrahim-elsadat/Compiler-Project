## 2025-05-15 - [Lexical Scanner Optimization]
**Learning:** Significant performance gains can be achieved in a DFA-based scanner by replacing O(N) string lookups with O(1) character lookup tables and using `Dictionary.TryGetValue` to avoid redundant lookups. Caching the current character in a local variable also reduces indexer overhead in the inner loop.
**Action:** Always prefer O(1) lookups for character classification and DFA transitions in performance-critical code. Use `TryGetValue` for dictionary lookups when the value is needed.
