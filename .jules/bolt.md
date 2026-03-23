## 2025-03-24 - [C# Lexer Optimization]
**Learning:** Significant performance gains in lexers can be achieved by replacing repeated string concatenations with `StringBuilder` and using `Dictionary.TryGetValue` to reduce hash map lookups.
**Action:** Always prefer `StringBuilder` for building tokens in tight loops and `TryGetValue` over `ContainsKey` + indexer when retrieving values from a dictionary.
