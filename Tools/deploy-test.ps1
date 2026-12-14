param([string]$Server = $env:ECO_SERVER_DIR, [switch]$Start, [switch]$AutoValidate, [switch]$VerifyRestart)
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
$build = [IO.Path]::GetFullPath("$root/Build")
$target = [IO.Path]::GetFullPath("$build/IsolatedServer")
if (!$target.StartsWith($build+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)) { throw 'Destination hors Build' }
if (Test-Path "$target/process.json") {
    $running = Get-Content "$target/process.json" -Raw | ConvertFrom-Json
    $process = Get-Process -Id $running.pid -ErrorAction SilentlyContinue
    if ($process -and $process.Path -eq "$target\EcoServer.exe") { throw 'Le serveur de test tourne déjà.' }
}
if ((Test-Path $target) -and !(Test-Path "$target/SANCTUARY-ISOLATED-TEST.txt")) { throw 'Dossier non identifié comme serveur de test ; aucune modification.' }
New-Item -ItemType Directory -Force "$target/Configs", "$target/Mods/UserCode/SanctuaryModularTruck" | Out-Null
'Test local uniquement. Aucune sauvegarde de production copiée.' | Set-Content "$target/SANCTUARY-ISOLATED-TEST.txt"
if (!(Test-Path "$target/EcoServer.exe")) { Copy-Item "$Server/EcoServer.exe" "$target/EcoServer.exe" }
Copy-Item "$Server/steam_appid.txt" $target -Force
Get-ChildItem $Server -Filter '*.dll' | Copy-Item -Destination $target -Force
Copy-Item "$Server/Mods/__core__" "$target/Mods" -Recurse -Force
Get-ChildItem "$Server/Configs" -Filter '*.template' | ForEach-Object { Copy-Item -LiteralPath $_.FullName -Destination "$target/Configs/$($_.Name)" }
$network = Get-Content "$Server/Configs/Network.eco.template" -Raw | ConvertFrom-Json
$network.IPAddress = '127.0.0.1'; $network.RconIPAddress = '127.0.0.1'; $network.PublicServer = $false; $network.UPnPEnabled = $false
$network.GameServerPort = 3300; $network.WebServerPort = 3301; $network.RconServerPort = 3302; $network.SteamServerPort = 3303
$network.Name = 'Sanctuary Modular Truck LOCAL TEST'
$network | ConvertTo-Json -Depth 20 | Set-Content "$target/Configs/Network.eco" -Encoding utf8
$storage = Get-Content "$Server/Configs/Storage.eco.template" -Raw | ConvertFrom-Json
$storage.SaveName = 'SanctuaryModularTruck-Test'; $storage.StorageDirectory = 'Storage'; $storage.NewGameTemplate = ''
$storage | ConvertTo-Json -Depth 10 | Set-Content "$target/Configs/Storage.eco" -Encoding utf8
$stage = "$target/Mods/UserCode/SanctuaryModularTruck"
Copy-Item "$root/Source/*" $stage -Recurse -Force
$bundle = "$root/Build/Integration/SanctuaryModularTruck.unity3d"
if (!(Test-Path $bundle)) { throw 'Bundle intégré des cinq stockages absent ; assembler le prototype avant déploiement.' }
Copy-Item -LiteralPath $bundle -Destination "$stage/SanctuaryModularTruck.unity3d"
if($AutoValidate -or $VerifyRestart){
    Copy-Item -LiteralPath "$root/Tests/NativeServerChecks.cs.txt" -Destination "$stage/NativeServerChecks.cs" -Force
    $(if($VerifyRestart){'verify'}else{'initial'}) | Set-Content "$target/SANCTUARY-AUTORUN-045.txt"
    if(Test-Path "$target/SANCTUARY-AUTORUN-RESULT.txt"){Remove-Item -LiteralPath "$target/SANCTUARY-AUTORUN-RESULT.txt"}
} elseif(Test-Path "$target/SANCTUARY-AUTORUN-045.txt") {Remove-Item -LiteralPath "$target/SANCTUARY-AUTORUN-045.txt"}
Write-Output "Prototype à cinq stockages préparé : $target"
if ($Start) {
    # -nonetwork est une option native vérifiée dans Eco.Server.StartupInfo et StrangeCloudLogin.
    $process = Start-Process -FilePath "$target/EcoServer.exe" -ArgumentList '-nonetwork' -WorkingDirectory $target -WindowStyle Hidden -PassThru -RedirectStandardOutput "$target/stdout.log" -RedirectStandardError "$target/stderr.log"
    @{pid=$process.Id; started=(Get-Date).ToString('o'); path=$target; mode='nonetwork'} | ConvertTo-Json | Set-Content "$target/process.json"
    Write-Output "Processus $($process.Id), sans réseau de jeu ni RCON. Journaux : $target/stdout.log et Logs/. Résultat automatique : SANCTUARY-AUTORUN-RESULT.txt."
}
