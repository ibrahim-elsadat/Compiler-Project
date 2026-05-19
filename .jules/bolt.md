## 2025-05-15 - [O(1) Character and Keyword Lookups]
**Learning:** Replacing O(N) string searches (`IndexOf`) and redundant dictionary lookups (`ContainsKey` + indexer) with O(1) lookup tables and `TryGetValue` provides a significant (~24%) performance boost in a scanner's hot path.
**Action:** Always prefer array-based lookups for character classification and use `TryGetValue` to minimize hashing operations in critical loops.

## 2025-05-15 - [Repository Hygiene]
**Learning:** Committing build artifacts (`bin/`, `obj/`) and large temporary benchmark files bloats the repository and fails code reviews.
**Action:** Use `.gitignore` and ensure temporary verification files are deleted before submission.
