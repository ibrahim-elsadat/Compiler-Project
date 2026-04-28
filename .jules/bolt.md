## 2025-05-14 - Lexer Optimization
**Learning:** Replaced $O(N)$ character classification (`string.IndexOf`) with $O(1)$ lookup table (`int[256]`) and halved dictionary overhead by using `TryGetValue`. Also found a potential `IndexOutOfRangeException` where the transition table was size 95 but the `State` enum had 96 members (up to `State.CR`).
**Action:** Always use lookup tables for frequent character classification in scanners and prefer `TryGetValue` over `ContainsKey` + indexer. Verify array bounds against enum length.

## 2025-05-14 - Build Artifact Cleanup
**Learning:** Including `bin/` and `obj/` folders or temporary `.csproj` files in a PR is a blocking issue for code review.
**Action:** Ensure all build artifacts and temporary benchmarking files are deleted before the final submission.
