## 2025-05-14 - Character Classification Optimization
**Learning:** Replacing O(N) string searches (`String.IndexOf`) with a precomputed O(1) lookup table (`int[256]`) in a hot loop provides a significant performance boost (~13.5% in this case).
**Action:** Always prefer precomputed lookup tables for character-level classification in performance-critical scanners or parsers.

## 2025-05-14 - Dictionary Lookup Optimization
**Learning:** `TryGetValue` is more efficient than calling `ContainsKey` followed by the indexer, as it avoids a redundant hash lookup.
**Action:** Use `TryGetValue` when you need both to check for existence and retrieve the value from a dictionary.

## 2025-05-14 - Scoping and Refactoring Pitfalls
**Learning:** When refactoring nested logic (like the scanner's main loop), be extremely careful with variable scoping. Declaring a variable inside a block and attempting to reuse it in a sibling block will cause compilation errors in C#.
**Action:** Ensure refactored variables are scoped appropriately to their usage, or re-declare them as needed if they are local to specific logic branches.
