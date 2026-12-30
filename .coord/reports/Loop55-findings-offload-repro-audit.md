### 3. Reproduction

**Could not run:** the build exited with code **1** after a named-pipe access error. The selftest was not run, so there are no selftest counts or failing names.

Raw build error lines:

```text
C:\Program Files\dotnet\sdk\11.0.101\Roslyn\Microsoft.CSharp.Core.targets(97,5): error MSB3883: Unexpected exception:  [C:\Users\Neel\AppData\Local\Temp\Loop55-findings-offload-repro-7e76f79f354f48e8bd2b4cf5819d1b49\product\AntiNotepad\AntiNotepad.csproj]
C:\Program Files\dotnet\sdk\11.0.101\Roslyn\Microsoft.CSharp.Core.targets(97,5): error : Access to the path '\\.\pipe\LOCAL\dotnet_00d26034f42d48b29e8da71e596be328' is denied. [C:\Users\Neel\AppData\Local\Temp\Loop55-findings-offload-repro-7e76f79f354f48e8bd2b4cf5819d1b49\product\AntiNotepad\AntiNotepad.csproj]
    0 Warning(s)
    2 Error(s)
```

Both `build/repro-check` and `build/repro-data` are absent after cleanup.

READY: no - the build was blocked, so the selftest proof is missing.