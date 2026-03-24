## 2025-05-14 - [Character Lookup Optimization]
**Learning:** `String.IndexOf()` inside a lexical scanner loop is O(N) per character, leading to O(M*N) complexity where M is input size and N is alphabet size. Using a precomputed `int[]` lookup table for ASCII characters reduces this to O(M).
**Action:** Use lookup tables for character classification in performance-critical loops.
