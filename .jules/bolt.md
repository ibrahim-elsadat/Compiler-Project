## 2026-07-08 - O(1) Character Lookups and Static Data Relocation
**Learning:** Significant bottlenecks were found in redundant `chars.IndexOf` calls in the hot path of the DFA-based lexical scanner. Relocating data structures to a static constructor and using O(1) lookup tables provides a measurable performance boost.
**Action:** Always check for repeated string/list searches in inner loops of state machines and replace them with precomputed lookup tables.
