# High Noon on Netcup

High Noon connects to `wss://hs-relay.outofstack.dev` by default. Players share only a room code. The game host decides hits. The relay pairs connections and forwards frames. For a test endpoint, see the [developer override](../../tools/HighNoonRelay/README.md#development-relay).

## Cluster and DNS

- Use the **microk8s-netcup** kubectl context explicitly. The similarly named `microk8s` context is a different cluster. Keep kubeconfigs, registry credentials and TLS keys outside Git.
- Cloudflare has one DNS-only A record for `hs-relay.outofstack.dev` pointing to `62.83.161.150` with TTL 300. Check with `cf dns records list --zone outofstack.dev --name hs-relay.outofstack.dev`. Keep port 80 reachable for HTTP-01 renewal and 443 for WSS.
- The cluster provides Traefik, cert-manager and Calico. The namespaced Issuer uses the Traefik ingress class. Only the exact path `/` reaches the relay via the TLS entry point. The kubelet checks `/healthz` internally.
- The relay trusts one forwarding hop in Netcup's pod pool `10.1.0.0/16`. Keep the NetworkPolicy restricting access to Traefik pods in the `traefik` namespace. Recheck both the IP pool and selectors if moving clusters. Do not expose port 8080 through a public service.

## Continuous deployment

The [relay workflow](../../.github/workflows/relay.yml) builds and tests the Linux AMD64 image on relay pull requests. A push to `main` touching the workflow or relay inputs, or a manual run on `main`, also publishes to GHCR and deploys the tested digest. **Merging a relay change can disconnect active rooms.** Time merges around playtests.

The deploy job pulls the public image, sets the `relay` image on `deployment/high-noon`, waits for readiness, checks the digest and tests a room over public WSS. A failure marks the run red. Check the live image before retrying or rolling back. Use a fresh run on `main` to redeploy the latest code. Re-running an older deployment can restore older code.

### One-time CI access

1. Enable RBAC on Netcup. In GitHub, create the `netcup` environment with **Selected branches and tags** and a single branch rule for `main`.
2. With admin access to Netcup and `gh` signed in to GitHub, run `./deploy/k8s/configure-ci.ps1` from PowerShell 7.3+. It checks the branch rule and RBAC, applies [ci.yaml](ci.yaml) and saves a dedicated `RELAY_KUBECONFIG` environment secret. The admin kubeconfig stays local.
3. Keep changes to trusted workflows under review. The account can read and patch the named Deployment, including its pod template. It has no direct access to Secrets, other Deployments or cluster configuration.

To revoke access, delete the token with `kubectl --context=microk8s-netcup -n halfstep delete secret github-relay-token`. For rotation, rerun the setup script after deletion. Otherwise remove the GitHub environment secret too. The token is long-lived and the manifest contains no token value.

## Cluster bootstrap and infrastructure changes

Run from the repo root in PowerShell 7.3+ with the .NET 10 SDK and kubectl. If the default dotnet is a runtime only, pass `-Dotnet 'C:\Program Files\dotnet\dotnet.exe'`. The example pins the [first verified Netcup deployment](https://github.com/OutOfStack/Halfstep/actions/runs/52831350873). For updates, substitute the full image name and digest from the new workflow run.

```powershell
$image = 'ghcr.io/outofstack/halfstep-relay@sha256:d3b8da7ab68aa3ad1da50f8bade08c5c0bae5fd80f87a9b3b9e35fe3e79b2fd5'
./deploy/k8s/deploy.ps1 -Image $image
./deploy/k8s/deploy.ps1 -Image $image -Apply
```

The first command validates without deploying. The second applies only the Halfstep resources, waits for the rollout and certificate, then runs the real client transport through WSS. The smoke check pairs two clients, checks full-room rejection, verifies ordered traffic and a clean leave. It uses no Unity license.

## Operations

One pod holds all rooms in memory. Kubernetes restarts a failed process. For a bad image, roll back the deployment and repeat the smoke check.

```powershell
kubectl --context=microk8s-netcup -n halfstep get pods,ingress,certificates
kubectl --context=microk8s-netcup -n halfstep logs deployment/high-noon --tail=50
kubectl --context=microk8s-netcup -n halfstep rollout undo deployment/high-noon
kubectl --context=microk8s-netcup -n halfstep rollout status deployment/high-noon
dotnet run --project tools/HighNoonRelay -c Release -- --smoke-test wss://hs-relay.outofstack.dev
```

For private testing of limits and proxy handling use the [local self-tests](../../tools/HighNoonRelay/README.md#test). Keep load tests off the public endpoint. Validate independent client budgets from separate networks at the cross-platform playtest.
