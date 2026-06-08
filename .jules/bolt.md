## 2025-05-15 - [O(1) Character Lookup Optimization]
**Learning:** Replacing linear string searches (`chars.IndexOf`) with O(1) array-based lookups in the lexical scanner's hot path yielded a ~22.8% performance improvement. Additionally, ensuring that build artifacts (`bin/`, `obj/`) and temporary test files are removed before submission is critical for passing code reviews.
**Action:** Always prefer O(1) lookups for character classification in performance-critical loops and implement a strict cleanup step in the plan.
