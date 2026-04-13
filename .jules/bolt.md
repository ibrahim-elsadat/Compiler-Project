## 2025-05-15 - O(1) Character Classification and Dictionary Optimization
**Learning:** In lexical scanners, the inner loop character classification (e.g., `String.IndexOf`) and multiple dictionary lookups (`ContainsKey` + indexer) are significant bottlenecks. Precomputing lookup tables (int[256]) and using `TryGetValue` provides measurable gains.
**Action:** Always prefer O(1) lookup tables over O(N) string searches in performance-critical loops. Use `TryGetValue` to halve the hashing overhead for dictionary lookups.

## 2025-05-15 - Suppression of Console I/O for Benchmarking
**Learning:** `Console.WriteLine` is extremely slow and can mask logic optimizations.
**Action:** Redirect `Console.Out` to `StreamWriter(Stream.Null)` during performance benchmarking to isolate core logic execution time.
