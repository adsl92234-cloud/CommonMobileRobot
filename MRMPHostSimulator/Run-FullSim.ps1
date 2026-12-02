# 完整模擬測試啟動腳本：檢查服務 -> 啟動主程式 / MRSimulator -> 執行 MRMPHostSimulator
# 用法：.\Run-FullSim.ps1 [-Scenario basic] [-NoLaunch]   依腳本批次派送，結束碼 0 = 全部 PASS
#       .\Run-FullSim.ps1 -Gui [-NoLaunch]                 開啟模擬器視窗，手動決定派送時機
param(
	[string]$Scenario = "basic",
	[switch]$NoLaunch,
	[switch]$Gui
)
$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
if (-not (Test-Path (Join-Path $root "CommonMobileRobot.sln"))) { $root = $PSScriptRoot }

function Test-Port($port) { [bool](Get-NetTCPConnection -State Listen -LocalPort $port -ErrorAction SilentlyContinue) }

foreach ($s in @(@{N="Mosquitto";P=1883}, @{N="MySQL";P=3306})) {
	if (-not (Test-Port $s.P)) { Write-Host "$($s.N) 未在 port $($s.P) 監聽，請先啟動。" -ForegroundColor Red; exit 1 }
	Write-Host "$($s.N) OK (port $($s.P))" -ForegroundColor Green
}

$main = Join-Path $root "CommonMobileRobot\bin\Debug\CommonMobileRobot.exe"
$sim  = Join-Path $root "MRSimulator\bin\Debug\MRSimulator.exe"
$host_ = Join-Path $root "MRMPHostSimulator\bin\Debug\MRMPHostSimulator.exe"
$json = Join-Path $root "MRMPHostSimulator\bin\Debug\Scenarios\$Scenario.json"
foreach ($f in @($main, $sim, $host_, $json)) { if (-not (Test-Path $f)) { Write-Host "找不到：$f (請先建置方案)" -ForegroundColor Red; exit 1 } }

if (-not $NoLaunch) {
	if (-not (Get-Process CommonMobileRobot -ErrorAction SilentlyContinue)) {
		Start-Process $main -WorkingDirectory (Split-Path $main)
		Write-Host "已啟動主程式，等待初始化..."
		Start-Sleep -Seconds 10
	}
	if (-not (Get-Process MRSimulator -ErrorAction SilentlyContinue)) {
		Start-Process $sim -WorkingDirectory (Split-Path $sim)
		Write-Host "已啟動 MRSimulator，請在其畫面按 Connect / UR 連線後繼續。"
		Read-Host "就緒後按 Enter 開始派送"
	}
}

if ($Gui) { Start-Process $host_ -WorkingDirectory (Split-Path $host_); exit 0 }

# MRMPHostSimulator 為視窗程式，經管線執行才會等待結束並顯示輸出
& $host_ $json | Out-Host
exit $LASTEXITCODE
