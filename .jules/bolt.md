## 2025-05-15 - Lexical Scanner Optimization
**Learning:** O(1) character lookup tables and `TryGetValue` significantly reduce overhead in the lexer's hot path (inner loops).
**Action:** Always prefer O(1) lookups for character classification and dictionary access in performance-critical sections.
