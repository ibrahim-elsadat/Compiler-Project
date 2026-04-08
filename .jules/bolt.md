## 2025-05-14 - Character Classification Bottleneck
**Learning:** Using `String.IndexOf` for character classification in a tight loop is O(N) where N is the number of valid characters. A precomputed `int[256]` lookup table provides O(1) performance and significantly speeds up the scanner logic.
**Action:** Use lookup tables for character classification in performance-critical scanners.

## 2025-05-14 - Redundant Dictionary Lookups
**Learning:** Using `ContainsKey` followed by an indexer access (`dict[key]`) results in two hash lookups. `TryGetValue` performs only one.
**Action:** Prefer `TryGetValue` when retrieving values from a dictionary if the existence of the key is already being checked.

## 2025-05-14 - Console I/O Bottleneck
**Learning:** In this application, `Console.WriteLine` is a massive performance bottleneck that masks logic improvements during benchmarking.
**Action:** Suppress or redirect console output when measuring the performance of core logic.
