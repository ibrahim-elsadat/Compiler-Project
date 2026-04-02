# Bolt's Journal - Critical Learnings

## 2025-05-14 - Character Classification and Dictionary Access
**Learning:** In a lexical scanner's main loop, replacing $O(N)$ string searches (`IndexOf`) with $O(1)$ array lookups and using `TryGetValue` to halve dictionary access operations significantly improves performance. In this C# implementation, excluding console I/O, the scanning logic became ~62% faster.
**Action:** Always precompute mappings for frequently checked character sets and avoid redundant dictionary lookups by using `TryGetValue`.

## 2025-05-14 - Avoid Committing Build Artifacts
**Learning:** Running `dotnet build` or `dotnet run` generates `bin/` and `obj/` directories containing large binaries and metadata. Committing these results in massive diffs and repository bloat.
**Action:** Ensure `bin/` and `obj/` are excluded from commits and deleted after local verification.
