# ADR 0003: Identity Provider (Keycloak) y gestión de secretos (Infisical)

**Status:** Accepted  
**Date:** 2025

## Context

El contexto Identity (personas: adoptantes, donantes, staff) debe ofrecer autenticación y autorización. Se prioriza aprendizaje de OAuth2/OIDC transferible a otros IdPs, sin coste (proyecto educativo). Además, las configuraciones sensibles (connection strings, claves) no deben quedar en ConfigMaps en claro; se desea un vault tipo Azure Key Vault pero sin coste.

## Decisiones

### IdP: Keycloak

- **Keycloak** self-hosted (Docker) como Identity Provider.
- Las APIs (PetsRegistry, ShelterAdoption, Identity, etc.) validan JWT emitidos por Keycloak (issuer/audience).
- Un mismo token identifica al usuario (`sub` → PersonId) y puede llevar roles/scopes; todas las APIs confían en el mismo issuer.
- Realm por defecto: crear manualmente un realm (p. ej. `pet-shelter`) y un client para las APIs; más adelante se puede usar un realm por tenant (multi-tenant).
- Flujo actual para pruebas: login en Keycloak (http://localhost:8180) → obtener token → usar en Bruno en header `Authorization: Bearer <token>`.
- La autenticación JWT en las APIs es **opcional**: solo se activa cuando está configurado `Authentication:JwtBearer:Authority` (p. ej. `http://localhost:8180/realms/pet-shelter`). Si no se configura, las APIs siguen sin exigir token (comportamiento actual).

### Secretos: Infisical

- **Infisical** self-hosted (Docker Compose) como vault de secretos: PostgreSQL + Redis + backend Infisical.
- Alternativa sin Infisical: Kubernetes Secrets (o Sealed Secrets) para entornos K8s.
- Las APIs siguen leyendo configuración desde `IConfiguration` (appsettings + env vars); la integración con Infisical (inyección de secretos desde el vault) se puede añadir después vía CLI/SDK de Infisical.

### Contexto Identity (servicio)

- Bounded context **Identity** implementado como servicio .NET (Domain, Application, Infrastructure, Api).
- Gestiona entidad **Person**; publica eventos **PersonRegistered**, **PersonUpdated** en RabbitMQ (exchange `identity-events`).
- Persistencia: MongoDB (misma base que otros contextos para simplicidad local); el plan de plataforma contempla PostgreSQL para Identity en el futuro.
- El `sub` del token de Keycloak se asociará a `PersonId` en el servicio Identity (registro/vinculación de usuario IdP ↔ Person).

## Consecuencias

- Keycloak e Infisical añaden dos contenedores (Keycloak) y tres (Infisical: postgres, redis, backend) al stack local.
- Las APIs quedan preparadas para JWT; para exigir autenticación en un endpoint se añadirá `[Authorize]` cuando corresponda.
- Infisical permite practicar Redis (usado por el backend) y un flujo de secretos centralizado sin coste.
