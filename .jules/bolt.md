## 2026-07-11 - [Scanner Character Lookup Optimization]
**Learning:** Replacing string-based `IndexOf` calls with a pre-computed `O(1)` lookup table in the hot path significantly reduces character processing time by ~75% in micro-benchmarks. Process startup overhead and I/O can mask these gains in short-running scripts.
**Action:** Always prefer O(1) lookup tables for character/token classification in performance-critical loops.
