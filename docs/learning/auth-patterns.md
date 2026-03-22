# Patrones de autenticación y autorización (Pet Shelter)

Referencia de los patrones usados y su origen, para alinear la app con prácticas estándar.

## Patrones en uso

| Patrón | Descripción | Referencia |
|--------|-------------|------------|
| **Identity Provider (IdP)** | Servicio que autentica usuarios y emite tokens (OAuth2/OIDC). Las APIs confían en el IdP, no en contraseñas. | OAuth 2.0 / OpenID Connect (IETF, OpenID Foundation). |
| **OAuth 2.0 + OpenID Connect (OIDC)** | OAuth2 para autorización (acceso a recursos); OIDC para identidad. Tokens: access_token (autorización) + id_token (identidad). | RFC 6749 (OAuth2), OpenID Connect Core. |
| **JWT** | Formato estándar de tokens firmados; las APIs validan firma y claims sin llamar al IdP en cada request. | RFC 7519. |
| **Resource Server** | Cada API valida el JWT (firma, issuer, audience) y extrae `sub` (PersonId) y roles para autorización. | RFC 6750 (Bearer Token). |
| **BFF (Backend for Frontend)** | Opcional: capa entre el frontend (Angular) y el IdP/APIs; guarda sesión/tokens en servidor y evita exponer refresh tokens en el navegador. | OAuth 2.0 for Native and Mobile Apps (IETF). |
| **Token segregation / Split Token** | Patrón avanzado: dividir el token en componentes de menor privilegio en el API gateway (least privilege). Para aprender más adelante. | Curity "Split Token", RFC 8693 (Token Exchange). |

## En este proyecto

- **IdP:** Keycloak (Docker). Realm y client configurados manualmente; el mismo token sirve para todas las APIs.
- **APIs:** Validación JWT con `Microsoft.AspNetCore.Authentication.JwtBearer`; Authority = URL del realm de Keycloak. Activación opcional vía configuración `Authentication:JwtBearer:Authority`.
- **Identity:** Contexto que gestiona Person y publica PersonRegistered/PersonUpdated; asociará `sub` del token a PersonId.
- **Secretos:** Infisical (Docker Compose) para centralizar secretos; ver [runbook Infisical](../runbook/infisical.md).

## Configuración JWT (Keycloak) en desarrollo

Por defecto las APIs **no** exigen token (para poder usar Bruno sin Keycloak). Para activar la validación JWT, añadir en `appsettings.Development.json` o variables de entorno (con Keycloak y el realm creados):

```json
{
  "Authentication": {
    "JwtBearer": {
      "Authority": "http://localhost:8180/realms/pet-shelter",
      "Audience": "pet-shelter-api"
    }
  }
}
```

Crear en Keycloak (http://localhost:8180, admin/admin):

1. Realm `pet-shelter`.
2. Client `pet-shelter-api` (tipo: OpenID Connect), access type según el flujo (p. ej. confidential para backend, public para SPA).
3. Obtener token vía Authorization Code o Direct Access Grants y usar en Bruno: `Authorization: Bearer <access_token>`.

Los endpoints no llevan `[Authorize]` por defecto; cuando se quiera exigir autenticación, se añadirá el atributo al endpoint correspondiente.
