## 2025-05-22 - [Transition Table Size and O(1) Lookups]
**Learning:** The DFA transition table size must exactly match the number of states in the enum (96) to avoid IndexOutOfRangeException. Implementing O(1) character lookup tables (charIdxLookup and check1Lookup) provides a significant performance boost over O(N) IndexOf calls.
**Action:** Always ensure array sizes match enum counts and use O(1) lookups for character classification in lexers.
