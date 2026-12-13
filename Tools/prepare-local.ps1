param([Parameter(Mandatory)][string]$EcoServer,[Parameter(Mandatory)][string]$EcoClient,[Parameter(Mandatory)][string]$SemiTruckArchive)
$ErrorActionPreference='Stop'
$root=Split-Path $PSScriptRoot
$env:ECO_SERVER_DIR=(Resolve-Path -LiteralPath $EcoServer).Path
$env:ECO_CLIENT_DIR=(Resolve-Path -LiteralPath $EcoClient).Path
if(!(Test-Path "$EcoServer/Mods/__core__")){throw 'Matching Eco server core source is required.'}
$archive=(Resolve-Path -LiteralPath $SemiTruckArchive).Path
$sha=(Get-FileHash -LiteralPath $archive).Hash.Substring(0,12)
$target=[IO.Path]::GetFullPath("$root/References/semitruck-local-$sha")
New-Item -ItemType Directory -Force "$root/References/Server143","$root/Build" | Out-Null
Add-Type -AssemblyName System.IO.Compression.FileSystem
if(!(Test-Path -LiteralPath $target)){
 $zip=[IO.Compression.ZipFile]::OpenRead($archive)
 try {foreach($entry in $zip.Entries){$path=[IO.Path]::GetFullPath((Join-Path $target $entry.FullName));if(!$path.StartsWith($target+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Unsafe archive path'}}}finally{$zip.Dispose()}
 [IO.Compression.ZipFile]::ExtractToDirectory($archive,$target)
}
if(!(Test-Path "$target/Mods/UserCode/SemiTruck/SemiTruck.unity3d")){throw 'Unexpected original Semi Truck archive layout.'}
& dotnet run --project "$root/Tools/Extractor/Extractor.csproj" --configuration Release -- "$EcoServer/EcoServer.exe" "$root/References/Server143"
if($LASTEXITCODE -ne 0){throw 'Server assembly extraction failed'}
Get-ChildItem -LiteralPath $EcoServer -Filter '*.dll' | Copy-Item -Destination "$root/References/Server143" -Force
Write-Output 'Local references prepared. Do not commit References or extracted game resources.'
