# Sends a packed Wispwild to the owner's Xbox and waits until it is installed. Run it only when the owner has said yes and the game is closed.
#   powershell -ExecutionPolicy Bypass -File unity\tools\xbox\send.ps1 -Package "<path to the .msix>"
#   -Check: only asks whether the Xbox would take a package; sends nothing.
# The Xbox's page (Device Portal) hands every visitor a token and wants it back with each request that changes something; without it the answer is 403.
# https://learn.microsoft.com/en-us/windows/uwp/debug-test-perf/device-portal (CSRF Protection and Scripting)
# No login is used or asked for. If the page wants one (401), stop and tell the owner.
param([string]$Package, [string]$Xbox = '192.168.0.18', [switch]$Check)
$api = "https://${Xbox}:11443"; $jar = [IO.Path]::GetTempFileName(); $body = [IO.Path]::GetTempFileName(); $code = 1
function Get-State { $c = curl.exe -k -sS -m 20 -b $jar -o $body -w '%{http_code}' "$api/api/app/packagemanager/state"; @{ code = $c; text = (Get-Content -Raw $body) } }
try {
  $page = curl.exe -k -sS -m 20 -c $jar -o NUL -w '%{http_code}' "$api/"
  if ($page -ne '200') { "The Xbox's page answered $page. Is it on, in Dev Mode, with this address?"; return }
  $token = (Get-Content $jar | Where-Object { $_ -match 'CSRF-Token' }) -split "`t" | Select-Object -Last 1
  if (-not $token) { 'The page handed out no token.'; return }
  if ($Check) {
    $c = curl.exe -k -sS -m 20 -b $jar -H "X-CSRF-Token: $token" -X POST -H 'Content-Length: 0' -o $body -w '%{http_code}' "$api/api/app/packagemanager/package?package=none.msix"
    if ($c -eq '400') { 'READY: the Xbox takes packages from this PC.'; $code = 0 } else { "NOT READY: $c $(Get-Content -Raw $body)" }; return }
  $file = Get-Item -LiteralPath $Package -ErrorAction Stop; $name = $file.Name
  "Sending $name ($([math]::Round($file.Length / 1MB)) MB)"
  $c = curl.exe -k -sS -m 420 -b $jar -H "X-CSRF-Token: $token" -F "$name=@$($file.FullName)" -o $body -w '%{http_code}' "$api/api/app/packagemanager/package?package=$name"
  "The Xbox answered $c"; if ($c -notin '200', '202') { Get-Content -Raw $body; return }
  # 204: still at work. 200: finished, with how it went.
  for ($i = 0; $i -lt 40; $i++) { Start-Sleep 3; $s = Get-State; if ($s.code -eq '204') { continue }; "Install: $($s.code) $($s.text)"; if ($s.code -eq '200' -and $s.text -match '"Success"\s*:\s*true') { $code = 0 }; break }
  $list = curl.exe -k -sS -m 20 -b $jar "$api/api/app/packagemanager/packages"
  'On the Xbox now: ' + (([regex]::Matches("$list", 'Wispwild[\w.]*_[\d.]+_x64') | ForEach-Object { $_.Value } | Sort-Object -Unique) -join ', ')
} finally { [IO.File]::Delete($jar); [IO.File]::Delete($body); if ($code) { 'NOT DONE' } else { 'DONE' } }
exit $code
