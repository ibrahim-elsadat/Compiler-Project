
## 2026-05-01 - [C# Scanner Optimization]
**Learning:** Replaced O(N) string index lookups with an O(1) character lookup table and reduced dictionary hashing overhead using TryGetValue. Relocated static data structures to a static constructor to avoid repeated allocation. Discovered that C# variable scope within 'if' blocks is strict; 'out' variables must be declared in the outer scope if reused across multiple branches.
**Action:** Always declare 'out' variables in the narrowest common parent scope when using TryGetValue in complex conditional logic.
