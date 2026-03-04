# Pet Shelter - Deploy to local Kubernetes (Docker Desktop)
# Run from repo root: terraform -chdir=terraform init && terraform -chdir=terraform apply -auto-approve
# Or: .\scripts\deploy.ps1

terraform {
  required_version = ">= 1.0"
}

# Project root (parent of this terraform directory)
variable "project_root" {
  type        = string
  description = "Absolute path to repo root (default: parent of terraform dir)"
  default     = null
}

locals {
  root = coalesce(var.project_root, dirname(path.module))
}

# Step 1: Build Docker images (so Docker Desktop K8s can use them)
resource "null_resource" "docker_build" {
  triggers = {
    always = timestamp()
  }
  provisioner "local-exec" {
    command = <<-EOT
      docker build -t petshelter/petsregistry:latest -f PetsRegistry/Dockerfile .
      docker build -t petshelter/eventecho:latest -f EventEcho/Dockerfile .
      docker build -t petshelter/shelteradoption:latest -f ShelterAdoption/src/ShelterAdoption.Api/Dockerfile .
    EOT
    working_dir = local.root
    interpreter = ["PowerShell", "-Command"]
  }
}

# Step 2: Apply Kubernetes manifests (depends on images being built)
resource "null_resource" "kubectl_apply" {
  depends_on = [null_resource.docker_build]
  triggers = {
    manifests = fileset("${local.root}/k8s", "*.yaml")
  }
  provisioner "local-exec" {
    command     = "kubectl apply -f k8s/"
    working_dir = local.root
    interpreter = ["PowerShell", "-Command"]
  }
}

output "next" {
  value       = "Run: kubectl get pods -n pet-shelter"
  description = "Check pod status"
}
