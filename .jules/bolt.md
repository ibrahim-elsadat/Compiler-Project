## 2025-05-14 - [Compound Scanner Optimization]
**Learning:** Combining O(1) character classification lookup tables, `Dictionary.TryGetValue`, and moving data structures to static fields in a C# lexical scanner yielded a ~61% performance improvement. The O(1) lookup table was the most significant contributor as it replaced an $O(N)$ `string.IndexOf` call inside the innermost loop of a nested loop structure.
**Action:** Always look for O(N) string/list searches inside hot loops and replace them with O(1) lookups.
