# Bolt's Journal - project_scanner

## 2025-05-15 - Initial Assessment
**Learning:** The lexical scanner uses `string.IndexOf` to classify characters before looking them up in a transition table. This is O(N) per character. It also performs redundant dictionary lookups using `ContainsKey` followed by the indexer.
**Action:** Replace `string.IndexOf` with a precomputed O(1) lookup table and use `TryGetValue` for dictionary lookups.
