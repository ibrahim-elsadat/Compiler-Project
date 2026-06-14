## 2025-05-14 - [State Machine Refactoring]
**Learning:** When refactoring a large state machine table, ensuring all transition entries are preserved is critical for correctness. Verification via diff against baseline output is essential to catch missing logic.
**Action:** Always use a baseline output comparison (bit-for-bit parity) when refactoring lexical scanners or similar state-heavy logic.
