## 2024-05-10 - Character classification lookup
**Learning:** Replacing `string.IndexOf` (O(N)) with an array lookup table (O(1)) in the inner scanning loop significantly improves performance for small but frequently called operations.
**Action:** Use lookup tables for character-level classification in future lexical scanners.

## 2024-05-10 - Repository Hygiene in Sandbox
**Learning:** The sandbox environment may lack a `.gitignore` and modern .NET build tools generate a lot of artifacts (`bin/`, `obj/`) that must be excluded from PRs.
**Action:** Always add or update `.gitignore` and ensure temporary build files/benchmarking outputs are cleaned up before submission.
