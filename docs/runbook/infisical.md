# Infisical (gestión de secretos)

Infisical se usa como vault de secretos (similar a Azure Key Vault), sin coste en self-hosted. Usa PostgreSQL y Redis.

## Levantar Infisical

Infisical va incluido en el deploy a Kubernetes. Desde la raíz del repo:

```powershell
.\scripts\deploy.ps1
```

Tras el deploy, el gateway expone Infisical en:

- **UI / signup:** http://localhost:30880/admin/signup (también http://localhost:30880/infisical/ redirige ahí).
- **PostgreSQL:** servicio `infisical-postgres`, usuario `infisical`, contraseña `infisical`, base `infisical` (cambiar en producción).
- **Redis:** servicio `infisical-redis`, sin contraseña en dev.

## Variables de entorno (K8s)

En los manifiestos `k8s/infisical.yaml` ya están definidas:

- `DB_CONNECTION_URI`: PostgreSQL (servicio `infisical-postgres`).
- `REDIS_URL`: Redis (`infisical-redis`).
- `ENCRYPTION_KEY`: debe ser **exactamente 32 caracteres** (32 bytes UTF-8) para AES-256. En el manifest hay un valor de desarrollo; en producción generar uno seguro (p. ej. 32 caracteres aleatorios o `openssl rand -base64 32` y usar `ROOT_ENCRYPTION_KEY` si la versión de Infisical lo indica).
- `AUTH_SECRET`: mínimo 32 caracteres; en prod usar `openssl rand -base64 32`.
- `BIND_ADDRESS`: `0.0.0.0` para escuchar en el cluster.

Si el pod `infisical-backend` entra en CrashLoopBackOff con "Invalid key length", revisar que `ENCRYPTION_KEY` tenga exactamente 32 caracteres (o usar `ROOT_ENCRYPTION_KEY` en base64 según la documentación de la versión desplegada).

## Operador en Kubernetes (local = productivo)

Para que en local (Docker Desktop + Kubernetes) los secretos se inyecten desde Infisical al cluster (igual que en producción), se usa el **Infisical Secrets Operator**. El script `deploy.ps1` lo instala con Helm en el namespace `infisical-operator` y aplica el recurso `InfisicalSecret` que sincroniza secretos al Secret `identity-secret` en `pet-shelter`.

### Pasos una sola vez

1. **Crear proyecto y entorno en Infisical**  
   En http://localhost:30880 (tras el deploy): signup → crear organización → crear proyecto (ej. slug `pet-shelter`) → crear entorno (ej. `dev`).

2. **Crear Machine Identity (Universal Auth)**  
   Organization Settings → Access Control → Identities → Create identity. Asignar rol y nombre (ej. "identity-operator"). En el método de autenticación elegir **Universal Auth** y anotar **Client ID** y **Client Secret**.

3. **Dar acceso al proyecto**  
   En el proyecto → Project Settings → Access Control → Machine Identities → Add identity → seleccionar la identidad creada y rol (ej. Admin o el que permita leer secretos).

4. **Crear secretos en Infisical**  
   En el proyecto, entorno `dev`, añadir las claves que usa Identity (los nombres deben coincidir con lo que espera la app):
   - `RabbitMQ__UserName`, `RabbitMQ__Password`
   - Opcional: `MongoDB__ConnectionString`, etc.  
   La doble barra baja (`__`) es el separador de secciones en la config de .NET.

5. **Crear el Secret de credenciales en el cluster**  
   Con el Client ID y Client Secret de la Machine Identity:

   ```powershell
   kubectl create secret generic infisical-identity-auth -n pet-shelter `
     --from-literal=clientId="<client-id>" `
     --from-literal=clientSecret="<client-secret>"
   ```

   No usar el archivo de ejemplo con valores reales; es solo plantilla (ver `k8s/infisical-identity-auth-secret.yaml.example`).

6. **Ajustar InfisicalSecret si es necesario**  
   En `k8s/infisical-secret-identity.yaml` se puede cambiar `spec.authentication.universalAuth.secretsScope.projectSlug` y `envSlug` si no usas `pet-shelter` / `dev`. Tras editar:

   ```powershell
   kubectl apply -f k8s/infisical-secret-identity.yaml
   ```

El operador sincroniza cada 60 s (configurable en `syncConfig.resyncInterval`). El deployment de Identity ya usa `secretRef: identity-secret`; cuando el operador rellena ese Secret desde Infisical, los pods reciben los secretos sin cambiar el manifest. Si aún no existe `infisical-identity-auth`, el operador no podrá sincronizar hasta que lo crees; puedes seguir usando el Secret estático `k8s/identity-secret.yaml` como respaldo hasta entonces.

## Uso con las APIs

### Identity (integrado)

El servicio **Identity** usa `OLT.Extensions.Configuration.Infisical` para cargar secretos desde Infisical cuando están configuradas las variables de entorno. Si no están configuradas, usa `appsettings.json` y env vars como siempre.

**Con el operador:** los secretos se inyectan vía Secret de K8s `identity-secret` (sincronizado desde Infisical). No hace falta exponer `INFISICAL_*` al pod de Identity; basta con que los nombres en Infisical coincidan con las claves que espera la app (p. ej. `RabbitMQ__UserName`).

**Variables de entorno para Identity (opcionales, si no usas operador):**

| Variable | Descripción |
|----------|-------------|
| `INFISICAL_PROJECT_ID` | ID del proyecto en Infisical |
| `INFISICAL_ENVIRONMENT` | Slug del entorno (ej. `dev`, `prod`) |
| `INFISICAL_CLIENT_ID` | Client ID de la Machine Identity (Universal Auth) |
| `INFISICAL_CLIENT_SECRET` | Client Secret de la Machine Identity |
| `INFISICAL_SECRET_PATH` | Ruta de secretos (default: `/`) |
| `INFISICAL_URL` | URL del backend (self-hosted: `http://infisical-backend:8080`) |

**Despliegue en K8s:** Las credenciales (RabbitMQ, etc.) pueden venir del Secret estático `k8s/identity-secret.yaml` (respaldo) o del operador que rellena `identity-secret` desde Infisical. La config no sensible va en `k8s/configmaps.yaml`. En prod no commitear valores reales en el Secret estático.

### Otras APIs

PetsRegistry, ShelterAdoption y EventEcho siguen usando solo `appsettings.json` y variables de entorno. La integración con Infisical se puede añadir de forma similar.

Redis se reutiliza aquí para aprender el stack (cache, sesiones); Infisical lo usa internamente para colas y cache.
