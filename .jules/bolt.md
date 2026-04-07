## 2025-05-14 - Character Classification and Dictionary Lookups
**Learning:** In the hot loop of a lexical scanner, O(N) operations like `string.IndexOf` significantly degrade performance. Additionally, using `ContainsKey` followed by an indexer access on a `Dictionary` causes redundant hashing.
**Action:** Use precomputed O(1) lookup tables for character classification (with bounds checks for non-ASCII) and `TryGetValue` for single-pass dictionary lookups. Ensure transition tables are fully initialized to avoid incorrect state transitions.
