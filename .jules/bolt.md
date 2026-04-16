## 2025-05-14 - Optimized character classification in lexical scanner
**Learning:** Replacing `string.IndexOf` with a precomputed `int[256]` lookup table in the scanner's hot path significantly improves performance by reducing character classification from O(N) to O(1).
**Action:** Always prefer O(1) lookup tables for character-level processing in parsers and scanners. Include bounds checks for non-ASCII characters.
