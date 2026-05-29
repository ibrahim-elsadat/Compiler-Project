# Bolt's Performance Journal

## 2025-05-15 - Initial Profiling
**Learning:** The lexical scanner initializes a large dictionary and a 95x45 transition table on every execution. Using `chars.IndexOf` inside the inner loop results in O(N) character classification. A correction in `check2` is also needed for correctness.
**Action:** Relocate data structures to static fields and implement O(1) character lookup table.
