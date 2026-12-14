# Build, test and release

[Français](../fr/build.md)

Clone `https://github.com/sanctuaryeco/SanctuarySemiRemorque.git` and enter the directory. Tested development tools: .NET SDK 10.0.401, Python 3.13.13, Unity 6000.3.6f1, Blender 5.3, UnityPy 1.25.4 and Pillow 13.0.0. Python packages are pinned in requirements-dev.txt. Use your own legitimate matching Eco 14.3 client and server, including server `Mods/__core__` sources. The original Semi Truck 1.0.0 archive is an additional local asset dependency; its author’s MIT notice is retained, but its game art is not relicensed. No verified public upstream repository URL is available in the supplied archive; obtain the original package from its author/distribution channel rather than an unrelated fork.

Unity uses only the animation, assetbundle and physics modules in Packages/manifest.json. This particular build pipeline does not require checking the ModKit or RCC source into Unity: existing serialized components come from the original local bundle. The official ModKit is useful for documentation, but must be obtained through the official Eco account if used. Do not install editor/client stubs in the release.

```powershell
python -m pip install -r requirements-dev.txt --target Build/python-libs
./Tools/prepare-local.ps1 -EcoServer '<Eco server directory>' -EcoClient '<Eco client directory>' -SemiTruckArchive '<original semitruck-v100-9ash.zip>'
./Tools/compile-server.ps1 -Assemblies ./References/Server143
./Tools/run-core-tests.ps1
# Optional local asset rebuild; needs authorized game files, Unity and Blender:
$env:SANCTUARY_PLATE_FONT = '<locally licensed font file>'
./Tools/rebuild-assets.ps1 -Blender '<blender executable>' -UnityEditor '<Unity editor executable>' -UnityCli '<Unity CLI executable>' -Python python
./Tools/run-tests.ps1 -Python python
python Tools/package-public.py
```


prepare-local extracts local server references from the self-contained server executable and copies adjacent assemblies into ignored References/Server143. It sets ECO_SERVER_DIR and ECO_CLIENT_DIR for that PowerShell process. On later shells, set both again. For an existing SDK/reference directory, pass it directly to compile-server and set ECO_SERVER_DIR. The compiler output is a validation DLL in Build only. An installable Eco package ships the C# sources, not that DLL: Eco performs its own startup compilation/weaving.

The asset sequence generates the five original Blender bodies and icons, reads local native paint labels, builds the Unity bodies, prepares the native lift, bakes the lift, builds the independent-color driver and plate, then assembles/validates the final bundle. Resource metadata and streamed bytes must come from the same client bundle. This portable orchestration is provided for maintainers; a complete reconstruction on another machine is not certified, and the publication task intentionally did not rebuild the working game assets. A different licensed font can change the plate’s appearance. Generated Blender/FBX files are local outputs; their procedural sources are included.

Core tests run without Eco. The full suite needs generated model metadata, the original local truck and assembled bundle. NativeServerChecks.cs.txt is a test harness: copy it as .cs only into an isolated test server, never a production installation. The existing deploy-test helper creates a localhost-only development server; review it before use. Native RCON tooling requires a local test secret file under Build, never a committed password. No production upload or account configuration is automated.

CI checks source hygiene, portable core tests and source packaging on hosted runners. It cannot compile Eco code or build Unity art without proprietary references and installed tools. It does not publish an installable bundle. A manually dispatched source-release workflow verifies version/tag and MIT retention. GitHub’s automatic source archives are for developers only.

package-public.py creates a source ZIP from tracked files. --installable additionally requires binary_redistribution_approved=true in publication.json, an assembled bundle, and a valid rights review. This flag is not legal evidence: record the actual written permission first. A full package contains Mods/UserCode/SanctuaryModularTruck with 16 C# files and its .unity3d plus a single README.txt with installation steps and mandatory license notices. Test it on a copy of the world before manual deployment.

For an Eco update: verify client/server build IDs and Unity version, refresh local references, rerun discovery/startup checks, confirm managed script tables, wheel settings, pipe slots, item tags, stockpile meshes, inventory icons, paint persistence, loaded color independence, glyph rendering, 244 lift poses, 25 reloads, fluid and save/restart cases, real client joins, and multiplayer synchronization. Never repair a type mismatch by publishing proprietary DLLs or adding an unchecked client Behaviour.

For the isolated 0.4.5 restart regression, use deploy-test.ps1 with -AutoValidate -Start. This runs the test-only harness under -nonetwork, so no game connection or RCON is opened. Wait for SANCTUARY-AUTORUN-RESULT.txt to contain PASS initial (the save is flushed), stop only that isolated process, then run with -VerifyRestart -Start. The second result must contain PASS verify and the log must contain five SMT RESTART PASS entries. Never copy NativeServerChecks.cs.txt into a production mod folder. RCON tooling is only for separately configured network-enabled isolated servers.
