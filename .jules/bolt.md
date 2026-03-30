## 2025-05-14 - [Scanner Optimization]
**Learning:** In a C# scanner, replacing `String.IndexOf()` with a precomputed `int[256]` lookup table significantly reduces overhead in the core loop. Using `Dictionary.TryGetValue()` also avoids redundant lookups when the key is known to exist.
**Action:** Always prefer O(1) character classification lookups over O(N) string searches in performance-critical loops.
