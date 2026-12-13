param([string]$Python = 'python')
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
& dotnet run --project "$root/Tests/CoreTests.csproj" --configuration Release 2>&1 | Tee-Object "$root/Build/tests-core.log"
if ($LASTEXITCODE -ne 0) { throw 'Tests C# échoués' }
& $Python "$root/Tests/test_geometry.py" 2>&1 | Tee-Object "$root/Build/tests-geometry.log"
if ($LASTEXITCODE -ne 0) { throw 'Tests géométriques échoués' }
& $Python "$root/Tests/test_game_bundle.py" 2>&1 | Tee-Object "$root/Build/tests-bundle.log"
if ($LASTEXITCODE -ne 0) { throw 'Tests du bundle intégré échoués' }
& $Python "$root/Tests/test_paint_zones.py" 2>&1 | Tee-Object "$root/Build/tests-paint-zones.log"
if ($LASTEXITCODE -ne 0) { throw 'Zones de peinture des surfaces physiques incorrectes' }
