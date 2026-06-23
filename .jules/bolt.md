## 2025-06-23 - [O(1) Character Lookup in Lexer]
**Learning:** The lexical scanner used `String.IndexOf` on a 45-character string for every single input character to determine state transitions. This $O(N)$ search in the hot path significantly throttled throughput.
**Action:** Implement a precomputed lookup table (LUT) of size 256 for ASCII characters to map them to transition table indices in $O(1)$, especially in tight scanning loops.
