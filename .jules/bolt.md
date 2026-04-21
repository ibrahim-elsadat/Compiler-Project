## 2025-04-21 - Baseline established
**Learning:** Initial benchmark for 7.1MB file (100k reps) is ~0.113s.
**Action:** Proceed with O(1) character lookup and other optimizations.

## 2025-04-21 - Optimization Results
**Learning:** Combined optimizations (O(1) lookups, TryGetValue) reduced average execution time from ~0.113s to ~0.098s (approx. 13% improvement) on a 7.1MB file.
**Action:** The logic bug fix in check2 ensures '->' operator is correctly identified, which might have minor performance implications due to different branching but improves correctness.
