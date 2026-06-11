## 2025-05-14 - [Lexical Scanner Optimization]
**Learning:** Replacing $O(N)$ string searches (`IndexOf`) with $O(1)$ character lookup tables and using `Dictionary.TryGetValue` in the hot path of a lexical scanner can yield significant performance gains (~55% improvement).
**Action:** Always prefer precomputed lookup tables for character classification and state transitions in scanner logic.

## 2025-05-14 - [Repository Hygiene]
**Learning:** Committing build artifacts (`bin/`, `obj/`) and large temporary test files (`code_large.txt`) is unprofessional and violates repository standards.
**Action:** Explicitly delete all temporary files and build artifacts before final submission. Use `.gitignore` to prevent future accidents.
