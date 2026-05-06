## 2024-05-06 - Optimized Lexical Scanner Performance
**Learning:** Character classification using `string.IndexOf` in a hot loop is a major bottleneck. Replacing it with a precomputed `int[256]` lookup table provides O(1) performance and significant speedups. Additionally, using `TryGetValue` instead of `ContainsKey` + indexer access halves the dictionary lookup overhead.
**Action:** Always prefer O(1) lookup tables for character classification in parsers/lexers and use `TryGetValue` for efficient dictionary access.

## 2024-05-06 - Transition Table Array Size Bug
**Learning:** The `State` enum had 96 members (including `State.CR` at index 95), but the `tranTable` was initialized with size 95, leading to potential `IndexOutOfRangeException`.
**Action:** Always verify that transition table sizes match the total count of states in the associated Enum.
