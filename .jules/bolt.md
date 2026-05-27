## 2025-05-14 - [C# Scanner Optimization]
**Learning:** Relocating large data structures (Keywords Dictionary, Transition Table) to static fields initialized once in a static constructor significantly reduces per-run overhead. O(1) character lookup table replaces expensive `IndexOf` calls in the hot path. Inclusion of build artifacts (`bin/`, `obj/`) in PRs must be avoided.
**Action:** Always check for repeated allocations and O(N) searches in lexical scanner loops. Maintain repository hygiene by excluding build artifacts.
