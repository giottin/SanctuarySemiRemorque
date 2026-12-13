param([Parameter(Mandatory)][string]$Assemblies,
      [string]$Core = (Join-Path $env:ECO_SERVER_DIR 'Mods/__core__'),
      [string]$Source = (Join-Path (Split-Path $PSScriptRoot) 'Source'),
      [string]$Name = 'SanctuaryModularTruck.Validation')
$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot
New-Item -ItemType Directory -Force "$root/Build" | Out-Null
$sdkVersion = (& dotnet --version).Trim()
$dotnetRoot = Split-Path (Get-Command dotnet).Source
$csc = Join-Path $dotnetRoot "sdk/$sdkVersion/Roslyn/bincore/csc.dll"
$framework = Get-ChildItem "$dotnetRoot/packs/Microsoft.NETCore.App.Ref" -Directory | Sort-Object { [version]$_.Name } -Descending | Select-Object -First 1
$frameworkRef = Get-ChildItem "$($framework.FullName)/ref" -Directory | Select-Object -First 1
$refs = @{}
foreach ($dll in (Get-ChildItem -LiteralPath $frameworkRef.FullName -Filter '*.dll')) { $refs[$dll.Name] = $dll.FullName }
foreach ($dll in (Get-ChildItem -LiteralPath $Assemblies -Filter '*.dll')) {
    try { [void][Reflection.AssemblyName]::GetAssemblyName($dll.FullName); $refs[$dll.Name] = $dll.FullName } catch [System.BadImageFormatException] { }
}
$argsFile = "$root/Build/$Name.rsp"
$lines = @('-nologo','-target:library','-langversion:latest','-nullable:disable',"-out:`"$root/Build/$Name.dll`"")
$lines += @($refs.Values | Sort-Object | ForEach-Object { "-r:`"$_`"" })
$lines += @(Get-ChildItem -LiteralPath $Core -Recurse -Filter '*.cs' | ForEach-Object { '"'+$_.FullName+'"' })
$lines += @(Get-ChildItem -LiteralPath $Source -Recurse -Filter '*.cs' | ForEach-Object { '"'+$_.FullName+'"' })
$lines | Set-Content -LiteralPath $argsFile -Encoding utf8
Set-Content "$root/Build/$Name.log" '' -Encoding utf8
& dotnet $csc "@$argsFile" 2>&1 | Tee-Object "$root/Build/$Name.log"
if ($LASTEXITCODE -ne 0) { throw "Compilation Eco échouée : $LASTEXITCODE" }
"Compilation C# réussie : $(Get-Date -Format o)" | Add-Content "$root/Build/$Name.log"
Write-Output "Compilation C# réussie. Cela ne valide pas le jeu, la sérialisation Fody ou les bundles."
