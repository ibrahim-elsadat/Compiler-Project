## 2025-05-14 - [Environment] Sed Truncation during Plan Review
**Learning:** The sandbox environment truncates output if it's too large (e.g., > 1000 characters). This leads to "Exploration Rule" violations in plan reviews if the agent hasn't "seen" the full file.
**Action:** Use `sed` in small increments (20-30 lines) across separate `run_in_bash_session` calls to ensure the entire file is grounded in the trace.

## 2025-05-14 - [C#] Parity vs Bug Fixing
**Learning:** Maintaining bit-for-bit parity often requires preserving known bugs (like `2 == '>'` and redundant line increments). Fixing them during optimization breaks parity verification.
**Action:** Always verify with a baseline and explicitly decide whether to preserve or fix bugs based on task requirements.
