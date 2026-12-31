#Requires -Version 7.3
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$repo = 'OutOfStack/Halfstep'
$envPath = "repos/$repo/environments/netcup"
$environment = gh api $envPath | ConvertFrom-Json
$rules = gh api "$envPath/deployment-branch-policies" | ConvertFrom-Json
if (!$environment.deployment_branch_policy.custom_branch_policies -or
    $rules.total_count -ne 1 -or $rules.branch_policies[0].type -ne 'branch' -or
    $rules.branch_policies[0].name -cne 'main') {
    throw 'Restrict the netcup GitHub environment to the main branch before uploading credentials.'
}

$context = 'microk8s-netcup'
$scope = @("--context=$context", '--namespace=halfstep')
$server = kubectl @scope config view --minify -o jsonpath='{.clusters[0].cluster.server}'
if ($server -ne 'https://62.83.161.150:16443') { throw 'Unexpected Netcup API endpoint.' }
$identity = '--as=system:serviceaccount:halfstep:github-relay'
$PSNativeCommandUseErrorActionPreference = $false
$access = kubectl @scope auth can-i get secrets $identity
if ($LASTEXITCODE -ne 1 -or $access -cne 'no') {
    throw 'Cannot confirm that the relay account is denied access to secrets. Check MicroK8s RBAC.'
}
$PSNativeCommandUseErrorActionPreference = $true
kubectl @scope apply -f "$PSScriptRoot/ci.yaml"
kubectl @scope auth can-i patch deployment/high-noon $identity
kubectl @scope wait --for='jsonpath={.data.token}' secret/github-relay-token --timeout=30s
$data = (kubectl @scope get secret github-relay-token -o json | ConvertFrom-Json).data
if (!$data.token -or !$data.'ca.crt') { throw 'Missing service account data.' }

# Construct a fresh config so the operator's credentials never leave this machine.
$config = @{
    apiVersion = 'v1'
    kind = 'Config'
    'current-context' = $context
    clusters = @(@{ name = $context; cluster = @{ server = $server; 'certificate-authority-data' = $data.'ca.crt' } })
    contexts = @(@{ name = $context; context = @{ cluster = $context; namespace = 'halfstep'; user = 'github-relay' } })
    users = @(@{ name = 'github-relay'; user = @{ token = [Text.Encoding]::UTF8.GetString([Convert]::FromBase64String($data.token)) } })
}
$config | ConvertTo-Json -Depth 6 -Compress | gh secret set RELAY_KUBECONFIG --env netcup --repo $repo
