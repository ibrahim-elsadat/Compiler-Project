## 2025-05-14 - Lexical Scanner Optimization
**Learning:** In a C# lexical scanner, replacing `String.IndexOf` with a precomputed `int[]` lookup table (O(1)) in the hot path provides a significant speedup (measured ~30-40% on large inputs). Additionally, using `Dictionary.TryGetValue` instead of `ContainsKey` + indexer access halves the number of dictionary lookups.
**Action:** Always prefer O(1) lookup tables for character classification and `TryGetValue` for keyword resolution in performance-critical scanning loops.
