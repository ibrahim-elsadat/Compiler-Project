# Bolt Performance Journal

## 2025-05-15 - Initial Profiling and Bug Discovery
**Learning:** Found a logic bug in `check2` where `2 == '>'` was used instead of `l2 == '>'`. This would cause incorrect tokenization for certain operators. Also identified that `chars.IndexOf` and `check1` are O(N) operations called in the hot path.
**Action:** Fix the `check2` bug and implement O(1) lookup tables for character classification and operator checks.

## 2025-05-15 - Data Structure Initialization
**Learning:** The `keywords` dictionary and `tranTable` were being initialized inside the `Main` method (or would be in a per-scan method), which adds unnecessary overhead.
**Action:** Move these to static fields initialized once in a static constructor.
