## 2025-05-15 - Lexical Scanner Optimization
**Learning:** Character classification using O(N) `IndexOf` in a hot loop is a major bottleneck. Replacing it with an O(1) lookup table (`int[256]`) significantly improves performance. Suppressing `Console.WriteLine` during benchmarking is essential to isolate logic-level performance gains from I/O overhead.
**Action:** Always prefer array-based lookup tables for character classification in performance-critical code paths.
