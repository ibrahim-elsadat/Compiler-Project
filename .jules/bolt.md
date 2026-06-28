## 2025-05-15 - DFA Lexical Scanner Optimizations
**Learning:** Relocating large data structures (like 95x45 transition tables and keyword dictionaries) to a static constructor significantly reduces per-run allocation overhead. Precomputing character classification and lookup tables (O(1)) provides a substantial speed boost in the scanner's hot path compared to repeated string/conditional operations.
**Action:** Always check for repeated allocations of static-natured data and look for O(1) alternatives to string-based lookups in performance-critical loops.
