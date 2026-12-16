param([Parameter(Mandatory=$true)][string]$Game,
      [Parameter(Mandatory=$true)][string]$CecilPath,
      [string]$OriginalDir='')
$ErrorActionPreference='Stop'
$CecilPath=(Resolve-Path $CecilPath).Path
$Game=(Resolve-Path $Game).Path
if([Reflection.AssemblyName]::GetAssemblyName($CecilPath).Version.ToString() -ne '0.11.4.0'){throw 'Use Mono.Cecil 0.11.4'}
$files=@{KolonyTools='UmbraSpaceIndustries\MKS';USITools='000_USITools'}
$hash=@{KolonyTools='6AEE2781F17651B943F36F1336E37085023DFCD365A5B6AF66939279D0F5DAD0';USITools='B67965E8C41A79634B17216E987222F57D4A5E1D584FA2FF92A803F72243FAC0'}
$w=Join-Path ([IO.Path]::GetTempPath()) ('MKS-CN-'+[guid]::NewGuid())
New-Item -Type Directory "$w\original","$w\stage"|Out-Null
foreach($name in $files.Keys){
 $path=if($OriginalDir){Join-Path $OriginalDir "$name.dll"}else{"$Game\GameData\$($files[$name])\$name.dll"}
 if((Get-FileHash $path).Hash -ne $hash[$name]){throw "Unsupported or already patched $name.dll"}
 Copy-Item -LiteralPath $path -Destination "$w\original"
}
Copy-Item "$PSScriptRoot\*.tsv" $w
dotnet build "$PSScriptRoot\patch.csproj" "-p:CecilPath=$CecilPath" -o "$w\build" -v:q
if($LASTEXITCODE){throw 'Build failed'}
Push-Location $Game
try{
 dotnet "$w\build\patch.dll" $w
 if($LASTEXITCODE){throw 'Patch failed'}
 Get-FileHash "$w\stage\*.dll"|ForEach-Object {"$($_.Hash) $($_.Path)"}
}finally{Pop-Location}
