## 2026-07-07 - [O(1) Lookups and Dictionary Optimization]
**Learning:** Replacing string-based character searches and redundant dictionary lookups in the lexical scanner's hot path yields significant (up to 84%) performance gains. Preserving legacy logic quirks (e.g., `2 == '>'`) is essential for maintaining bit-for-bit output parity in legacy systems.
**Action:** Always look for O(N) operations in tight loops and replace them with O(1) lookup tables. Use `TryGetValue` to avoid double dictionary hashing.
