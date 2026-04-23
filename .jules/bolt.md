## 2025-04-23 - O(1) Character Index Lookup Table
**Learning:** Replacing O(N) string-based character index searching (`chars.IndexOf(c)`) with an O(1) precomputed `int[256]` lookup table yielded a significant performance boost in the lexical scanner's core loop, especially when combined with a boolean lookup table for operator classification.
**Action:** Use precomputed lookup tables for character classification and indexing in performance-critical loops to avoid repeated O(N) searching and complex conditional branching.
