## 2025-05-25 - [O(1) Character Lookup Table]
**Learning:** Replacing `chars.IndexOf` (O(N)) with an `int[256]` lookup table (O(1)) in the hot path of a lexical scanner provides a massive speedup (~50% in this case). Relocating static data like transition tables to a static constructor also avoids redundant initialization.
**Action:** Always look for O(N) searches inside character-processing loops and replace them with O(1) lookups if the character set is small (e.g., ASCII).

## 2025-05-25 - [Repository Hygiene]
**Learning:** Even if a performance agent achieves significant speedups, including build artifacts (bin/obj) or temporary benchmark files in the PR is a blocking issue for code review.
**Action:** Ensure all temporary files, binaries, and large test datasets are deleted before final submission. Use a `.gitignore` to prevent accidental inclusion.
