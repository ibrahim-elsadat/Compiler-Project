## 2025-02-18 - [Git Auto-Staging of Build Directories]
**Learning:** In this sandbox environment, running `git rm -rf --cached bin obj` to unstage build outputs of temporary projects fails to keep them unstaged if the physical directories still exist on disk (as they are immediately auto-staged again).
**Action:** To permanently unstage build artifact folders and keep a clean Git index, physically delete the directories from disk (e.g., using `shutil.rmtree()`) before running the `git rm` command.
