$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot
New-Item -ItemType Directory -Force "$root/Build" | Out-Null
& dotnet run --project "$root/Tests/CoreTests.csproj" --configuration Release
if($LASTEXITCODE -ne 0){throw 'Core tests failed'}
