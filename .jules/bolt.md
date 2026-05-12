## 2025-05-15 - Lexical Scanner Optimization
**Learning:** Replacing `chars.IndexOf` with a precomputed `int[256]` lookup table and using `Dictionary.TryGetValue` significantly improves scanner performance by reducing O(N) searches and redundant hashing. Suppressing console I/O during benchmarks is critical to measure actual logic performance.
**Action:** Always prefer O(1) lookups for character classification in performance-critical loops. Ensure data structures are static and initialized once.
