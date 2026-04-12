## 2025-04-12 - Character classification and dictionary optimization
**Learning:** In character-by-character scanners, replacing 'String.IndexOf' (O(N)) with a precomputed 'int[256]' lookup table (O(1)) significantly reduces overhead. Additionally, replacing 'Dictionary.ContainsKey' followed by indexer access with 'Dictionary.TryGetValue' avoids redundant hashing and lookup operations.
**Action:** Always favor O(1) lookups in hot loops and use 'TryGetValue' to eliminate double lookups in C# dictionaries.
