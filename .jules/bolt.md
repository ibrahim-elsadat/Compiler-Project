# Bolt's Journal - Critical Learnings

## 2025-05-15 - Baseline for project_scanner
**Learning:** The project is a legacy C# lexical scanner with heavy initialization inside the Main method and inefficient lookups in the hot path.
**Action:** Relocate initialization to static constructor and implement O(1) lookups for characters and keywords.
