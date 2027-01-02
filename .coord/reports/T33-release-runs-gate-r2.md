# T33-release-runs-gate-r2

- Decoded previous notes as UTF-8 independently of the console, ignored a leading UTF-8 BOM, and restored the console encoding. Restored the release procedure; added both 30-minute job limits and the Silver early-exit guidance.
- Before fix: `Self-test did not refuse code-page-437 unchanged Unicode notes.` (exit 1).
- After fix: `code-page-437 unchanged Unicode notes: refused`; `release-check self-test: PASS` (exit 0).
- `try-release.ps1 -SelfTest`: could not run; sandbox denied creation of the temporary HKCU registry key. Claude must run it outside the sandbox. `git diff --check` passed. No app or network used.
- Lens review: accept, no proven findings. Deviation: launcher self-test blocked as above.
