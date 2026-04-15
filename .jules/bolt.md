## 2025-05-14 - [Lexical Scanner Optimization]
**Learning:** Significant performance gains can be achieved by replacing repeated string searches (`IndexOf`) and dictionary double-lookups with O(1) array lookups and `TryGetValue`. In C# CLI apps, Console I/O is a major bottleneck that can hide logic-level improvements if not suppressed during benchmarking.
**Action:** Always precompute character-to-index mappings for DFA scanners and use `TryGetValue` for keyword lookups. Redirect Console output to `Stream.Null` when measuring core logic throughput.
