# Bolt's Performance Journal ⚡

## 2025-05-14 - Initial Profiling of Lexical Scanner
**Learning:** The lexical scanner uses $O(N)$ string searches (`chars.IndexOf`) and multiple dictionary lookups per character in the hot path. Static initialization of data structures is missing, leading to potential re-allocation overhead.
**Action:** Implement $O(1)$ lookup tables for characters and operators, and use `TryGetValue` to minimize dictionary overhead.
