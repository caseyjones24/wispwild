# Runs on the Windows PC. Brings in one commit of the Unity project and builds it. Everything stays inside $Root.
param([Parameter(Mandatory)][ValidatePattern('^[0-9a-f]{40}$')][string]$Sha, [string]$What = 'Xbox', [string]$Root = "$env:USERPROFILE\Wispwild")
$ErrorActionPreference = 'Stop'; $ProgressPreference = 'SilentlyContinue'
$log = "$Root\build.log"; $state = "$Root\state.txt"
function Say($t) { $line = "$(Get-Date -Format HH:mm:ss) $t"; Add-Content $state $line }
try {
  Set-Content $state "commit $Sha $What"
  $zip = "$Root\src.zip"; Invoke-WebRequest "https://codeload.github.com/caseyjones24/wispwild/zip/$Sha" -OutFile $zip -UseBasicParsing
  $x = "$Root\src"; if (Test-Path $x) { Remove-Item $x -Recurse -Force }; Expand-Archive $zip $x
  $from = "$x\wispwild-$Sha\unity"; $to = "$Root\project"; New-Item -ItemType Directory -Force $to | Out-Null
  robocopy "$from\Assets" "$to\Assets" /E /NFL /NDL /NJH /NJS | Out-Null
  robocopy "$from\Packages" "$to\Packages" /E /NFL /NDL /NJH /NJS | Out-Null
  if (!(Test-Path "$to\ProjectSettings\ProjectVersion.txt")) { robocopy "$from\ProjectSettings" "$to\ProjectSettings" /E | Out-Null }
  Say 'files in place, Unity starts'
  $unity = "$env:ProgramFiles\Unity\Hub\Editor\6000.3.31f1\Editor\Unity.exe"; $target = if ($What -eq 'Xbox') { 'WindowsStoreApps' } else { 'Win64' }
  $p = Start-Process $unity -ArgumentList "-batchmode -quit -projectPath `"$to`" -buildTarget $target -executeMethod Build.$What -logFile `"$log`"" -PassThru -Wait
  Say "Unity ended with $($p.ExitCode)"; if ($p.ExitCode -ne 0) { throw 'Unity failed' }
  if ($What -eq 'Xbox') {
    $vs = & "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe" -latest -requires Microsoft.VisualStudio.Workload.Universal -property installationPath
    $out = "$Root\package"; if (Test-Path $out) { Remove-Item $out -Recurse -Force }
    & "$vs\MSBuild\Current\Bin\amd64\MSBuild.exe" "$to\Build\Xbox\Wispwild.sln" /m /v:m /p:Configuration=Master /p:Platform=x64 /p:AppxBundle=Never /p:UapAppxPackageBuildMode=SideloadOnly "/p:AppxPackageDir=$out\" *> "$Root\msbuild.log"
    Say "packaging ended with $LASTEXITCODE"; if ($LASTEXITCODE) { throw 'packaging failed' }
    Get-ChildItem $out -Recurse -Include *.msix, *.appx | ForEach-Object { Say "$($_.Length) $($_.FullName)" }
  }
  Say 'DONE'
} catch { Say "FAILED $_" }
