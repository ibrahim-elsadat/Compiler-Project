## 2025-05-14 - [Lookup Table Optimization in Lexical Scanner]
**Learning:** Replacing `string.IndexOf` (O(N)) with a precomputed array (O(1)) in the scanner's state transition loop yields a significant performance boost (~36% in micro-benchmarks). Maintaining output parity requires careful handling of non-ASCII characters and preserving existing logic quirks.
**Action:** Always check for repeated string searches in loops and consider precomputed lookup tables for character sets. Ensure bit-for-bit parity by explicitly handling characters outside the precomputed range (e.g., `c >= 256`).
