## 2025-05-23 - [Optimization & Hygiene]
**Learning:** Combining O(1) character/operator lookup tables with `TryGetValue` for keyword lookups significantly improves lexical scanner performance. However, performing optimizations in a sandbox that requires temporary project retargeting necessitates strict hygiene (cleaning `bin/`/`obj/` and reverting architectural changes) to avoid polluting the PR or violating project constraints.
**Action:** Always use temporary build configurations for verification and ensure `.gitignore` covers all modern and legacy build artifacts before submission.
