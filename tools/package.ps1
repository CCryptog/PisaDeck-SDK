$ErrorActionPreference = 'Stop'
Set-Location -LiteralPath (Split-Path $PSScriptRoot -Parent)
[xml]$project = Get-Content -Raw Plugin.Abstractions/Plugin.Abstractions.csproj
$version = $project.Project.PropertyGroup.Version
if ($env:GITHUB_REF_TYPE -eq 'tag' -and $env:GITHUB_REF_NAME -ne "v$version") { throw "Contract version mismatch" }
dotnet build Starter -c Release -m:1
if ($LASTEXITCODE) { throw 'Starter build failed' }
$temp = ".build/kit-$([Guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory -Force -Path $temp,'dist' | Out-Null
Copy-Item -LiteralPath 'Starter/PisaStarter.csproj','Starter/Starter.cs','Starter/plugin.json','README.md','Plugin.Abstractions/bin/Release/net10.0/PisaDeck.Plugin.Abstractions.dll' -Destination $temp
Compress-Archive -Path "$temp/*" -DestinationPath "dist/PisaDeck-SDK-v$version.zip" -Force
dotnet build "$temp/PisaStarter.csproj" -c Release -m:1
if ($LASTEXITCODE) { throw 'Offline SDK build failed' }
