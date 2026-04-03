## 2025-05-15 - [Scanner Loop Optimization]
**Learning:** In character-level scanners, repeated calls to `String.IndexOf` (O(N)) on character classification strings can significantly impact performance. Precomputing an `int[256]` lookup table (O(1)) reduces character classification overhead.
**Action:** Use a precomputed lookup table for character classification in hot scanner loops.

## 2025-05-15 - [Dictionary Lookup Optimization]
**Learning:** Redundant dictionary lookups using `ContainsKey` followed by the indexer can be replaced with `TryGetValue` to halve the number of lookups. Passing the resolved value to downstream methods further eliminates redundant access.
**Action:** Replace `ContainsKey` + indexer with `TryGetValue` and pass the resolved value to avoid additional lookups.
