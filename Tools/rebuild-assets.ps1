param([Parameter(Mandatory)][string]$Blender,[Parameter(Mandatory)][string]$UnityEditor,[Parameter(Mandatory)][string]$UnityCli,[string]$Python='python')
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot
if(!$env:ECO_CLIENT_DIR){throw 'Set ECO_CLIENT_DIR to the matching installed Eco client.'}
if(!$env:SANCTUARY_PLATE_FONT){throw 'Set SANCTUARY_PLATE_FONT to a locally licensed bold sans-serif font file (Arial Bold for the current build).'}
New-Item -ItemType Directory -Force "$root/Build" | Out-Null
function Check-Exit {if($LASTEXITCODE -ne 0){throw "Build stage failed with exit code $LASTEXITCODE"}}
function Run-Unity([string]$method){& $UnityCli run "$root/UnityProject" --editor-path $UnityEditor --timeout 600 --log-file "$root/Build/$method.log" --no-tail -- -executeMethod "SanctuaryCargoBuild.$method";Check-Exit}
Push-Location $root
try {
 $base=Get-ChildItem "$root/References/semitruck-*/Mods/UserCode/SemiTruck/SemiTruck.unity3d" | Select-Object -First 1
 if(!$base){throw 'Run prepare-local.ps1 with the original Semi Truck archive first.'}
 & $Python Tools/inspect-assets.py $base.FullName;Check-Exit
 & $Python Tools/measure-rig.py;Check-Exit
 & $Blender --background --factory-startup --python-exit-code 1 --python Tools/Blender/generate-cargo-models.py;Check-Exit
 & $Blender --background --factory-startup --python-exit-code 1 --python Tools/Blender/render-cargo-icons.py;Check-Exit
 & $Python Tools/generate-plate-glyphs.py;Check-Exit
 & $Python Tools/extract-truck-paint-reference.py;Check-Exit
 & $Blender --background --factory-startup --python-exit-code 1 --python Tools/Blender/generate-truck-paint-masks.py;Check-Exit
 Copy-Item Tools/Unity/SanctuaryCargoBuild.cs UnityProject/Assets/Editor/SanctuaryCargoBuild.cs -Force
 Run-Unity Build
 & $Python Tools/assemble-game-bundle.py --prepare-lift;Check-Exit
 Run-Unity BakeLiftRig
 & $Python Tools/assemble-game-bundle.py --prepare-colors;Check-Exit
 Run-Unity BuildCargoColorDriver
 Run-Unity BuildRearPlate
 & $Python Tools/assemble-game-bundle.py;Check-Exit
 foreach($method in 'ValidateCargoGeometry','ValidateInventorySprites','ValidateReloadCycles','ValidateLiftAnimation','ValidatePaintAndMountFixes','ValidateRearPlate'){Run-Unity $method}
} finally {Pop-Location}
