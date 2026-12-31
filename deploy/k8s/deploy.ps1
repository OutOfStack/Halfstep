# Run from this checkout with PowerShell 7. Without -Apply, validate locally against the cluster's schema.
#Requires -Version 7.3
param(
    [Parameter(Mandatory)]
    [ValidatePattern('^ghcr\.io/outofstack/halfstep-relay@sha256:[0-9a-f]{64}$', Options = 'None')]
    [string]$Image,
    [string]$Dotnet = 'dotnet',
    [switch]$Apply
)

$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$cluster = '--context=microk8s-netcup'
$scope = @($cluster, '--namespace=halfstep')
$mode = if ($Apply) { '--dry-run=none' } else { '--dry-run=client' }
$relay = (Get-Content -Raw -LiteralPath "$PSScriptRoot/relay.yaml").Replace('RELAY_IMAGE', $Image)
if ($Apply) { & $Dotnet --version }

kubectl $cluster apply $mode -f "$PSScriptRoot/namespace.yaml"
$relay | kubectl @scope apply $mode -f -
if ($Apply) {
    kubectl @scope rollout status deployment/high-noon --timeout=180s
}
kubectl @scope apply $mode -f "$PSScriptRoot/ingress.yaml"
if ($Apply) {
    kubectl @scope wait --for=create certificate/high-noon-tls --timeout=60s
    kubectl @scope wait --for=condition=Ready certificate/high-noon-tls --timeout=5m
    & $Dotnet run --project "$PSScriptRoot/../../tools/HighNoonRelay" -c Release -- --smoke-test wss://hs-relay.outofstack.dev
}
