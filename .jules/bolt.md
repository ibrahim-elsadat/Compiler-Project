## 2025-05-15 - Lexer Lookup Optimizations
**Learning:** Replacing (N)$ linear searches (like `chars.IndexOf`) and multiple equality checks in a tight lexer loop with (1)$ precomputed lookup tables yields significant performance gains. Additionally, `Dictionary.TryGetValue` is preferred over `ContainsKey` + indexer to halve dictionary lookups.
**Action:** Use static lookup tables and `TryGetValue` for performance-critical scanning logic.

## 2025-05-15 - Shell Interpolation in C# Heredocs
**Learning:** Writing C# code containing regex (e.g., `\\d+`) or backslashes into a file using a bash heredoc (e.g., `cat <<EOF`) can cause shell interpolation, leading to `CS1009: Unrecognized escape sequence` errors if backslashes are eaten by the shell.
**Action:** Always use quoted delimiters for heredocs (`cat <<'EOF'`) when the content includes literal backslashes or other characters sensitive to shell expansion.
