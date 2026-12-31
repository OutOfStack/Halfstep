# High Noon on Netcup

High Noon connects to `wss://hs-relay.outofstack.dev` by default. Players share only a room code. The game host decides hits. The relay pairs connections and forwards frames. For a test endpoint, see the [developer override](../../tools/HighNoonRelay/README.md#development-relay).

## Cluster and DNS

- Use the **microk8s-netcup** kubectl context explicitly. The similarly named `microk8s` context is a different cluster. Keep kubeconfigs, registry credentials and TLS keys outside Git.
- Cloudflare has one DNS-only A record for `hs-relay.outofstack.dev` pointing to `62.83.161.150` with TTL 300. Check with `cf dns records list --zone outofstack.dev --name hs-relay.outofstack.dev`. Keep port 80 reachable for HTTP-01 renewal and 443 for WSS.
- The cluster provides Traefik, cert-manager and Calico. The namespaced Issuer uses the Traefik ingress class. Only the exact path `/` reaches the relay via the TLS entry point. The kubelet checks `/healthz` internally.
- The relay trusts one forwarding hop in Netcup's pod pool `10.1.0.0/16`. Keep the NetworkPolicy restricting access to Traefik pods in the `traefik` namespace. Recheck both the IP pool and selectors if moving clusters. Do not expose port 8080 through a public service.

## Build and deploy

The [image workflow](../../.github/workflows/relay.yml) builds from the repository root, checks the packaged server and publishes a Linux AMD64 image to GHCR on pushes to the deployment branch or main. Pull requests only build and test. GitHub never receives a kubeconfig. The pinned image digest is printed in the workflow summary. Confirm the cluster can pull the package before updating.

Run from the repo root in PowerShell 7.3+ with the .NET 10 SDK and kubectl. If the default dotnet is a runtime only, pass `-Dotnet 'C:\Program Files\dotnet\dotnet.exe'`. The example pins the [first verified Netcup deployment](https://github.com/OutOfStack/Halfstep/actions/runs/52831350873). For updates, substitute the full image name and digest from the new workflow run.

```powershell
$image = 'ghcr.io/outofstack/halfstep-relay@sha256:d3b8da7ab68aa3ad1da50f8bade08c5c0bae5fd80f87a9b3b9e35fe3e79b2fd5'
./deploy/k8s/deploy.ps1 -Image $image
./deploy/k8s/deploy.ps1 -Image $image -Apply
```

The first command validates without deploying. The second applies only the Halfstep resources, waits for the rollout and certificate, then runs the real client transport through WSS. The smoke check pairs two clients, checks full-room rejection, verifies ordered traffic and a clean leave. It uses no Unity license.

## Operations

One pod holds all rooms in memory. An update, rollback or restart disconnects players. Check for active playtests before deploying. Kubernetes restarts a failed process. For a bad image, roll back the deployment and repeat the smoke check.

```powershell
kubectl --context=microk8s-netcup -n halfstep get pods,ingress,certificates
kubectl --context=microk8s-netcup -n halfstep logs deployment/high-noon --tail=50
kubectl --context=microk8s-netcup -n halfstep rollout undo deployment/high-noon
kubectl --context=microk8s-netcup -n halfstep rollout status deployment/high-noon
dotnet run --project tools/HighNoonRelay -c Release -- --smoke-test wss://hs-relay.outofstack.dev
```

For private testing of limits and proxy handling use the [local self-tests](../../tools/HighNoonRelay/README.md#test). Keep load tests off the public endpoint. Validate independent client budgets from separate networks at the cross-platform playtest.
