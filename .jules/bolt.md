## 2025-05-14 - Lexer Optimization Suite
**Learning:** Combining O(1) character lookups, static field relocation for data structures, and Dictionary.TryGetValue yields significant performance gains (~18% speedup measured) by reducing both algorithm complexity and repeated allocation/lookup overhead in the hot path.
**Action:** Always prioritize replacing O(N) linear searches with O(1) lookup tables for character classification and state transitions in scanner/parser logic.
