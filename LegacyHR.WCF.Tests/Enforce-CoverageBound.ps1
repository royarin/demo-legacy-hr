param(
    [Parameter(Mandatory = $true)]
    [string]$CoverageFile,
    [double]$Minimum = 25,
    [double]$Maximum = 30
)

if (-not (Test-Path -Path $CoverageFile)) {
    throw "Coverage file not found: $CoverageFile"
}

[xml]$coverageXml = Get-Content -Path $CoverageFile -Raw
$lineRate = [double]$coverageXml.coverage.'line-rate'
$lineCoverage = [math]::Round($lineRate * 100, 2)

Write-Host "Total line coverage: $lineCoverage%"

if ($lineCoverage -lt $Minimum -or $lineCoverage -gt $Maximum) {
    throw "Coverage out of target band. Expected $Minimum-$Maximum%, actual: $lineCoverage%"
}
