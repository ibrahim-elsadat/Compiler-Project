## 2025-05-14 - O(1) Character Lookup Optimization
**Learning:** Replacing O(N) `String.IndexOf` calls with a precomputed O(1) lookup array in a tight character-processing loop significantly improves scanner performance.
**Action:** Always check inner loops for linear searches in small, fixed alphabets and replace with direct indexing.

## 2025-05-14 - Repository Hygiene
**Learning:** The sandbox environment might contain or generate build artifacts (`bin/`, `obj/`) that should not be committed.
**Action:** Explicitly delete `bin/` and `obj/` directories and any temporary project files before submission.
