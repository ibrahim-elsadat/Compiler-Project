## 2025-05-14 - Lexical Scanner Optimization
**Learning:** O(N) linear searches in the innermost loop (like `chars.IndexOf`) and redundant dictionary lookups significantly degrade scanner performance.
**Action:** Use O(1) character lookup tables and `TryGetValue` to minimize overhead. Moving data initialization to a static constructor further improves repeated execution efficiency.

## 2025-05-14 - Console I/O Bottleneck
**Learning:** Console output in the sandbox environment is extremely slow and masks logic-level performance gains.
**Action:** Suppress `Console.Out` by redirecting to `StreamWriter(Stream.Null)` during benchmarking to accurately measure algorithmic improvements.

## 2025-05-14 - Array Bounds in Refactoring
**Learning:** When refactoring hardcoded sizes (like `tranTable`), always re-verify the dimensions against the actual data (like the `chars` string length). An off-by-one error in column size can lead to crashes on valid characters like `~`.
**Action:** Dynamically use `.Length` or carefully count characters when defining table bounds.
