## 2025-05-14 - Lexical Scanner Optimizations
**Learning:** Linear searches for character classification in a lexer's hot loop (e.g., `chars.IndexOf`) and redundant dictionary lookups (`ContainsKey` + indexer) are significant bottlenecks. O(1) lookup tables and `TryGetValue` provide measurable speedups.
**Action:** Always prefer precomputed arrays for character classification and `TryGetValue` for dictionary access in performance-critical code paths.
