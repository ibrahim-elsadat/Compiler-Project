## 2025-05-15 - [O(1) Character Lookup and TryGetValue]
**Learning:** Character-level classification using `string.IndexOf` in the hot loop of a scanner can be a significant bottleneck. Replacing it with a precomputed `int[256]` lookup table provides O(1) performance. Similarly, `Dictionary.TryGetValue` is more efficient than `ContainsKey` + indexer when you need the value.
**Action:** Use lookup tables for character classification and `TryGetValue` for dictionary lookups in performance-critical code paths.
