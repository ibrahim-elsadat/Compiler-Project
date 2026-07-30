# Bolt's Journal

## 2025-02-14 - Redundant Character Indexing and Process Pathing
**Learning:** In C# lexical scanners, character search using `chars.IndexOf` inside the transition loop can be called up to three times per matching character. Caching this search result in a local variable `charIdx` drastically reduces CPU search overhead, providing a ~10% end-to-end speedup. Additionally, when benchmarking with `subprocess`, not specifying the correct `cwd` can lead to uncaught `FileNotFoundException` in C#, which can be misconstrued as an extremely fast run.
**Action:** Always cache string index results in hot loops to eliminate redundant work, and always verify process exit codes and stderr when executing benchmarks via Python.
