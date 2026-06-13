## 2025-05-14 - [Lexical Scanner Optimization]
**Learning:** Replacing repeated `string.IndexOf` calls with a precomputed O(1) lookup array significantly improves scanning performance. Moving large data structure initializations (like transition tables) to a static constructor prevents redundant work in each execution or when multiple instances might be used.
**Action:** Always prefer O(1) lookups for character classification and state transitions in hot paths. Ensure all temporary build artifacts and benchmark files are removed before final PR to maintain repository hygiene.
