# Terraform — Deploy Pet Shelter to local K8s

Requires: Docker Desktop with Kubernetes enabled, and (optional) Ingress controller.

## One command (from repo root)

```powershell
terraform -chdir=terraform init
terraform -chdir=terraform apply -auto-approve
```

Run `init` once; then `apply -auto-approve` as needed. Terraform will:

1. Build the three Docker images.
2. Run `kubectl apply -f k8s/` (manifests).

## Alternative without Terraform: script

From repo root:

```powershell
.\scripts\deploy.ps1
```

Does the same (build + apply). Recommended for local dev.

## VS Code / Cursor task

1. `Ctrl+Shift+P` → **Tasks: Run Task**
2. Choose **Deploy Pet Shelter (K8s)** (script) or **Terraform apply (K8s)** (Terraform).
