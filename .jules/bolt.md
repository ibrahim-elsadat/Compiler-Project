## 2025-05-15 - [Repository Hygiene and Optimization]
**Learning:** Performance optimizations are moot if the PR is cluttered with binary artifacts (bin/obj) and scratch files. Always verify the file list before submission and include a .gitignore for C# projects.
**Action:** Always run a cleanup script and verify the repository state with `ls -R` before final submission. Ensure .gitignore covers [Bb]in/ and [Oo]bj/.
