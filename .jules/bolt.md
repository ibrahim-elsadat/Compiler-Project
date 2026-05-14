# Bolt's Performance Journal

## 2026-05-14 - Scanner Inner Loop Optimization

**Learning:** Replacing linear string searches (`chars.IndexOf`) with an O(1) character lookup table (`int[256]`) and using `Dictionary.TryGetValue` to halve the number of hash lookups significantly reduces lexical scanning overhead. Also found and fixed a bug where `check2` used a constant literal `2` instead of the second character parameter.

**Action:** Always prefer O(1) array lookups for character classification and use `TryGetValue` for keyword dictionaries in performance-critical loops. Ensure transition tables are sized correctly to accommodate all enum states.

**Impact:** Measured a ~30% reduction in execution time for a 50,000-line input file (from ~214ms to ~149ms).
