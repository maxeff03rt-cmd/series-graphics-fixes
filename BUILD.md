# Building FIX1BABY

The [ready-to-play download](https://github.com/maxeff03rt-cmd/series-graphics-fixes/releases/download/v0.3.1-test.46-fix1baby/FIX1BABY.zip) includes the launcher, engine and runtime. These notes are for contributors building the source.

Use Windows x64, Rust via rustup, the Visual Studio C++ desktop tools with MSVC, Windows SDK including DXC, .NET Framework 4.8 and Python 3.11 or newer. From this source folder, use a fresh PowerShell session.

```powershell
$root = (Get-Location).Path
$env:CARGO_PROFILE_RELEASE_DEBUG = '0'
$env:KELVAROQ_COMMIT = '233b89f + FIX1BABY'
$env:CARGO_ENCODED_RUSTFLAGS = @('-C','target-cpu=x86-64-v3',"--remap-path-prefix=$env:USERPROFILE=local","--remap-path-prefix=$root=project",'-C','link-arg=/PDBALTPATH:%_PDB%') -join [char]31
Set-Location engine
cargo build --release --locked -p kelvaroq-engine --bin kelvaroq-engine --bin kelvaroq-watch
Set-Location ..\launcher
cargo +stable build --release --locked
Set-Location ..
```

For a local runtime start from [the original test.46 package](https://github.com/fablinoo/kelvaroq/tree/233b89f471d19053ba3a5dbb10b76ae06cf6e372/bin). Preserve the upstream licenses. Replace the engine and watch helper under `native` from `engine/target/release`. From `launcher/target/release`, use `kelvaroq-launcher.exe` as `FIX1BABY.exe`, `kelvaroq.exe` as `kelvaroq-cli.exe`, and copy `kelvaroq-desktop.exe`, `kelvaroq-nvprofile.exe` and `kelvaroq_simd.dll` under their original filenames. The distributed package retains the upstream unmodified `kelvaroq_pq.dll` and vendor components. Replace the old top-level launcher entry in the file list. Record the new engine and watch file hashes in `native/build.json`.

The optional benchmark directory is excluded. When the user selects Benchmark and approves, the launcher retrieves those files from the commit above and checks the size and SHA-256 of every file. Only a complete verified folder is installed. The benchmark uses its own sample save. No benchmark executable is launched by the download itself.

The sources for the launcher, including its reference CPU module, and the engine are in this tree. The exact source archive for the bundled Unicorn runtime is included alongside the source in the release. See CREDITS.md, the license files, and the notices in the engine and launcher folders. Original project names are retained only for compatibility, attribution or technical identifiers.
