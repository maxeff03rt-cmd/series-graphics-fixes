# Series Graphics Fixes 1

An independent Windows x64 engine update for [fablinoo/kelvaroq 0.3.1-test.46](https://github.com/fablinoo/kelvaroq/tree/233b89f471d19053ba3a5dbb10b76ae06cf6e372). This is a community build, published independently of the upstream maintainers. Modified 23 December 2026.

## Changes

- **Hair** — Snapshot the CPU colour tables when recording commands so characters are less likely to swap hair colours for a frame. The first upload can still use the old timing before the shader identifies its textures.
- **Canal banks** — Correct displaced terrain triangles and their shadows on eligible 32-lane GPU paths. This addresses geometry at the water's edge. Water rendering itself is unchanged.
- **Phone gallery** — Synchronize 960 × 536 phone captures to address black patches at the top of new selfies and landscape photos. Photos already saved with black pixels cannot be repaired by this update.

## Install the engine update

1. Close the game and launcher. Make a separate copy of the original **0.3.1-test.46** Windows x64 portable folder. Use the version linked above, with its original runtime and shaders.
2. Download **Series-Graphics-Fixes-1-windows-x64-update.zip** from the release assets. The engine is unsigned. Check the archive against **SHA256SUMS.txt** using PowerShell's `Get-FileHash`.
3. Extract the archive. Copy the two files from its **native** folder into the **native** folder of your duplicate installation, replacing the engine and build receipt there.
4. Start the launcher from the duplicate. Shader preparation may run again. To roll back, close the duplicate and use the untouched original. Both copies can share settings and saves.

The update requires the original launcher and dependencies. No game files, saved photos, runtime DLLs or personal logs are included. The launcher expects the original engine filename. The community engine uses a separate title and icon.

## Checks and limitations

Each patch and the combined engine passed `cargo check`. Offline testing covered upload reuse, translation of terrain programs and synthetic photo readback. Visual results can vary with the scene, hardware and aspect ratio. No full gameplay or performance certification is implied. The upstream translator marks its corpus comparison as pending. The stock source also defaults to a different AMD indirect guard setting from the original prebuilt engine.

For a comparison, look at two characters in one scene, turn the camera along a canal retaining wall, then take and reopen a new selfie with sky at the top. Report the version, GPU family and reproduction steps. Avoid uploading saves, personal logs or shader caches.

## Build and license

The matching engine source is included in **Series-Graphics-Fixes-1-source.zip**. Build from its root using Windows x64, MSVC with the C++ desktop tools, a Windows SDK with DXC and the pinned Rust toolchain. Run the following in a new PowerShell session.

```powershell
Set-Location engine
$env:KELVAROQ_COMMIT = '233b89f + Series Graphics Fixes 1'
$env:CARGO_PROFILE_RELEASE_DEBUG = '0'
$env:CARGO_ENCODED_RUSTFLAGS = @('-C','target-cpu=x86-64-v3',"--remap-path-prefix=$env:USERPROFILE=local",'-C','link-arg=/PDBALTPATH:%_PDB%') -join [char]31
cargo build --locked --release -p kelvaroq-engine --bin kelvaroq-engine
```

The engine is licensed under GPL-3.0-or-later. See LICENSE, engine/NOTICE, engine/THIRD_PARTY.md and engine/licenses for authorship, additional terms and third-party licenses. Upstream names identify compatibility and attribution only.

## Credits

- The upstream engine contributors and the projects credited in NOTICE.
- Hair colour diagnosis and shader bindings by pedrovl97-netizen in LarpCity issue 3450, also described in [Vodka PR 1881](https://github.com/skuza-oss/vodka/pull/1881).
- Terrain analysis and algorithm by isitrunningonounce in [LarpCity issue 3609](https://git.gtahub.st/gamingwithhomie69/larpcity/issues/3609) and [PR 2978](https://git.gtahub.st/gamingwithhomie69/larpcity/pulls/2978).
- Cross-list readback diagnosis from [ka1qux/clancy-larp](https://github.com/ka1qux/clancy-larp/commit/8c114b887a12791786522ac7e99bba035e1eb7fe).
- Integration, testing and release preparation assisted by OpenAI Codex.
