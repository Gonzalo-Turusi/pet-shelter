# Deploy Pet Shelter to local Kubernetes (Docker Desktop)

param(
    [switch]$SkipBuild,
    [switch]$OnlyInfra,
    [switch]$OnlyApps,
    [switch]$NoRestart
)

$ErrorActionPreference = "Stop"

$ProjectRoot = Split-Path -Parent $PSScriptRoot
Set-Location $ProjectRoot

$Namespace = "pet-shelter"
$OperatorNamespace = "infisical-operator"
$K8sPath = "k8s"

$Images = @(
    @{ Name = "petshelter/petsregistry:latest"; Dockerfile = "PetsRegistry/Dockerfile" },
    @{ Name = "petshelter/eventecho:latest"; Dockerfile = "EventEcho/Dockerfile" },
    @{ Name = "petshelter/shelteradoption:latest"; Dockerfile = "ShelterAdoption/src/ShelterAdoption.Api/Dockerfile" },
    @{ Name = "petshelter/identity:latest"; Dockerfile = "Identity/Dockerfile" }
)

$InfraManifests = @(
    "$K8sPath/namespace.yaml",
    "$K8sPath/configmaps.yaml",
    "$K8sPath/identity-secret.yaml",
    "$K8sPath/rabbitmq.yaml",
    "$K8sPath/mongodb.yaml",
    "$K8sPath/infisical-postgres.yaml",
    "$K8sPath/infisical-redis.yaml",
    "$K8sPath/keycloak.yaml",
    "$K8sPath/infisical.yaml",
    "$K8sPath/infisical-secret-identity.yaml"
)

$AppManifests = @(
    "$K8sPath/petsregistry.yaml",
    "$K8sPath/eventecho.yaml",
    "$K8sPath/shelteradoption.yaml",
    "$K8sPath/identity.yaml",
    "$K8sPath/ingress.yaml",
    "$K8sPath/gateway.yaml"
)

$ApiDeployments = @(
    "petsregistry-api",
    "eventecho-api",
    "shelteradoption-api",
    "identity-api"
)

function Write-Step([string]$Message) {
    Write-Host "`n=== $Message ===" -ForegroundColor Cyan
}

function Require-Command([string]$Name) {
    $cmd = Get-Command $Name -ErrorAction SilentlyContinue
    if (-not $cmd) {
        throw "Required command not found: $Name"
    }
}

function Invoke-Kubectl([string[]]$Args) {
    & kubectl @Args
    if ($LASTEXITCODE -ne 0) {
        throw "kubectl failed: kubectl $($Args -join ' ')"
    }
}

function Invoke-Helm([string[]]$Args) {
    & helm @Args
    if ($LASTEXITCODE -ne 0) {
        throw "helm failed: helm $($Args -join ' ')"
    }
}

function Invoke-Docker([string[]]$Args) {
    & docker @Args
    if ($LASTEXITCODE -ne 0) {
        throw "docker failed: docker $($Args -join ' ')"
    }
}

function Apply-Manifest([string]$File) {
    Invoke-Kubectl @("apply", "-f", $File)
}

function Wait-Deployment([string]$Name, [int]$TimeoutSeconds = 180) {
    Invoke-Kubectl @("rollout", "status", "deployment/$Name", "-n", $Namespace, "--timeout=$($TimeoutSeconds)s")
}

function Wait-StatefulSet([string]$Name, [int]$TimeoutSeconds = 180) {
    Invoke-Kubectl @("rollout", "status", "statefulset/$Name", "-n", $Namespace, "--timeout=$($TimeoutSeconds)s")
}

function Restart-Deployment([string]$Name) {
    Invoke-Kubectl @("rollout", "restart", "deployment/$Name", "-n", $Namespace)
}

function Ensure-HelmRepo([string]$RepoName, [string]$RepoUrl) {
    $repoList = & helm repo list 2>$null
    if ($LASTEXITCODE -ne 0 -or -not ($repoList | Select-String -Pattern "^\s*$RepoName\s" -Quiet)) {
        Write-Host "Adding Helm repository $RepoName..." -ForegroundColor Cyan
        Invoke-Helm @("repo", "add", $RepoName, $RepoUrl)
    } else {
        Write-Host "Repository $RepoName already exists" -ForegroundColor DarkGray
    }

    Invoke-Helm @("repo", "update")
}

function Try-Clear-InfisicalMigrationLock {
    Write-Host "Clearing stale Infisical migration lock (if exists)..." -ForegroundColor Cyan
    & kubectl exec -n $Namespace deployment/infisical-postgres -- `
        psql -U infisical -d infisical -c "UPDATE infisical_migrations_lock SET is_locked = 0 WHERE index = 1;" 2>$null

    if ($LASTEXITCODE -ne 0) {
        Write-Host "Infisical migration lock table not present yet; continuing." -ForegroundColor DarkGray
    }
}

Require-Command docker
Require-Command kubectl
Require-Command helm

if (-not $SkipBuild -and -not $OnlyInfra) {
    Write-Step "Building Docker images"
    foreach ($image in $Images) {
        Write-Host "Building $($image.Name)..." -ForegroundColor Cyan
        Invoke-Docker @("build", "-t", $image.Name, "-f", $image.Dockerfile, ".")
    }
}

Write-Step "Preparing namespaces"
Apply-Manifest "$K8sPath/namespace.yaml"
& kubectl create namespace $OperatorNamespace --dry-run=client -o yaml | kubectl apply -f -
if ($LASTEXITCODE -ne 0) {
    throw "Failed to create/apply namespace: $OperatorNamespace"
}

Write-Step "Installing Infisical Secrets Operator"
Ensure-HelmRepo -RepoName "infisical" -RepoUrl "https://dl.cloudsmith.io/public/infisical/helm-charts/helm/charts/"
Invoke-Helm @(
    "upgrade", "--install",
    "--atomic",
    "--namespace", $OperatorNamespace,
    "--create-namespace",
    "infisical-secrets-operator",
    "infisical/secrets-operator"
)

if (-not $OnlyApps) {
    Write-Step "Applying infrastructure manifests"
    foreach ($manifest in $InfraManifests) {
        if (Test-Path $manifest) {
            Apply-Manifest $manifest
        }
    }

    Write-Step "Waiting for MongoDB"
    Wait-StatefulSet -Name "mongodb" -TimeoutSeconds 180

    Write-Step "Waiting for Infisical dependencies"
    Wait-Deployment -Name "infisical-postgres" -TimeoutSeconds 120
    Wait-Deployment -Name "infisical-redis" -TimeoutSeconds 120
    Try-Clear-InfisicalMigrationLock
    Wait-Deployment -Name "keycloak" -TimeoutSeconds 180
    Wait-Deployment -Name "infisical-backend" -TimeoutSeconds 240
}

if (-not $OnlyInfra) {
    Write-Step "Applying application manifests"
    foreach ($manifest in $AppManifests) {
        if (Test-Path $manifest) {
            Apply-Manifest $manifest
        }
    }

    if (-not $NoRestart) {
        Write-Step "Restarting gateway and APIs"
        Restart-Deployment -Name "pet-shelter-gateway"
        foreach ($deployment in $ApiDeployments) {
            Restart-Deployment -Name $deployment
        }
    }

    Write-Step "Waiting for application rollouts"
    Wait-Deployment -Name "pet-shelter-gateway" -TimeoutSeconds 180
    foreach ($deployment in $ApiDeployments) {
        Wait-Deployment -Name $deployment -TimeoutSeconds 180
    }
}

Write-Step "Pods status"
Invoke-Kubectl @("get", "pods", "-n", $Namespace)

Write-Step "Services status"
Invoke-Kubectl @("get", "svc", "-n", $Namespace)

Write-Host "`n=== Done ===" -ForegroundColor Green
$gatewayPort = & kubectl get svc pet-shelter-gateway -n $Namespace -o jsonpath='{.spec.ports[0].nodePort}' 2>$null
if ($gatewayPort) {
    Write-Host "Gateway: http://localhost:$gatewayPort/" -ForegroundColor Yellow
}
