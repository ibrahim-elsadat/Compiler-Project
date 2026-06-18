## 2025-05-22 - [O(1) Scanner Optimization]
**Learning:** Re-initializing large dictionaries and transition tables on every line is a significant bottleneck. Replacing `String.IndexOf` with an O(1) lookup table and using `Dictionary.TryGetValue` inside hot loops results in measurable speedups (~30% in this case).
**Action:** Always move static data structure initialization outside of the hot path (e.g., to a static constructor) and prefer O(1) lookup tables over linear string searches for character classification.
