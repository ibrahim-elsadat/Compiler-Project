## 2025-05-15 - [Lexical Scanner Optimization]
**Learning:** Significant performance gains (~30%) in a C# lexical scanner can be achieved by replacing O(N) string lookups with O(1) array lookups for character classification and state transition indices. Relocating data structures to static fields and using Dictionary.TryGetValue further reduces overhead in the hot path.
**Action:** Always check for repeated IndexOf calls and dictionary lookups in tight loops. Implement precomputed lookup tables for ASCII character sets.
