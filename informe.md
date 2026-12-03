# EC 4 — Informe de verificación

**Proyecto:** `Catalogo_Galactico_api` · **Actualizado:** 03-12-2026

## Seguridad implementada

| Riesgo | Control |
|---|---|
| Fuerza bruta/enumeración de cuentas | Contraseñas con `IPasswordHasher<Usuario>`, verificación ficticia ante correo inexistente y rate limit del login (5/min/IP). |
| Escalada de rol o token falsificado | Registro asigna `Usuario` sin aceptar rol del cliente; JWT valida firma, emisor, audiencia y vigencia, e incluye claim `role`. |
| Acceso a personaje ajeno (IDOR) | Lectura/escritura restringida al dueño o `Administrador`; las denegaciones 403 se registran con ruta y correlación. |

Cartas y eventos requieren autenticación, sin política de propiedad o rol de dueño/administrador en este alcance; queda por confirmar si se requiere esa restricción.

## Pruebas HTTP reales

Ejecutadas contra `http://localhost:8080` con las cuentas de prueba. No se almacenan credenciales, hashes ni JWT en este informe.

| Prueba | HTTP | `X-Correlation-Id` |
|---|---:|---|
| GET anónimo `/personajes` | **401** | `dee9728648fd4b37b9cd8a3f6a9b0767` |
| POST anónimo `/usuarios` | **401** | `1dd418c0fc54484bbf9d16972e1f9b7f` |
| Usuario: GET personaje propio | **200** | `57e5d1e5f0a74ca9923041109961b34b` |
| Usuario: GET personaje ajeno | **403** | `d2d7b115cbd24b38a8ddd379e945a3a6` |
| Usuario: PUT reseteo XP propio | **403** | `2b3976e19eb44b0fb0050537b6980139` |
| Administrador: GET personaje ajeno | **200** | `5c260b93fecd4ca68a11cdcbea3e9804` |
| Administrador: PUT reseteo XP | **200** | `c194cd602a7f4871a7e647c885540230` |

Log real de Serilog del acceso 403 a personaje ajeno:

```text
2026-12-03 14:44:29.319 WRN cid=d2d7b115cbd24b38a8ddd379e945a3a6 fingerprint=fc32b7a4aa440b98 Forbidden response for resource GET /personajes/4; correlation ID d2d7b115cbd24b38a8ddd379e945a3a6
2026-12-03 14:44:29.319 INF cid=d2d7b115cbd24b38a8ddd379e945a3a6 fingerprint=fc32b7a4aa440b98 GET /personajes/4 responded 403 in 17 ms for user 2
```

Campos del log correlacionado:

- **Fecha y hora (`2026-12-03 14:44:29.319`):** marca de tiempo del evento en Serilog.
- **Nivel (`WRN` / `INF`):** `WRN` indica advertencia de acceso prohibido; `INF` registra el resultado y cierre de la petición.
- **`cid` / `correlation ID`:** identificador `X-Correlation-Id` que vincula las dos líneas con la respuesta HTTP.
- **`fingerprint`:** huella del contexto de petición generada por el middleware a partir de IP y agente de usuario.
- **Método y recurso (`GET /personajes/4`):** operación y recurso solicitados.
- **Estado y duración (`403` en `17 ms`):** respuesta prohibida por la regla de acceso y tiempo de procesamiento.
- **`user 2`:** identificador del usuario autenticado que intentó acceder al recurso ajeno.

## Docker local

Docker 29.10.1 y Compose v5.8.1. Imagen local `catalogo-galactico-api:local`; `docker compose config --quiet` y `docker build` correctos. Compose levanta API y MySQL 8.4 en estado `healthy`; `/health` respondió **200** en `localhost:8080` y en una prueba `docker run` `localhost:8081` (`8081:8080`). `.env` se generó localmente con secretos; Git lo ignora. No se imprimieron sus valores.

Se corrigió el nombre de servicio con mayúsculas (`Catalogo_Galactico_api` causaba `invalid reference format`) a `api`; Compose se alineó a MySQL 8.4 según README. Las Data Protection keys no persisten al destruir contenedores efímeros sin volumen persistente, por lo que se regeneran al recrearlos.

## Docker Hub y Render

- **Docker Hub:** existe imagen local, pero no se verificó publicación pública ni se comprobó autenticación; nombre/URL públicos pendientes.
- **Render:** no hay URL o servicio desplegado verificado.
- **Forwarded headers:** `Program.cs` no registra ni usa `ForwardedHeaders`. Si se despliega tras proxy, configurar confianza solo para proxies/redes confiables y validar IP/rate limit; no aceptar `X-Forwarded-*` arbitrarios.
- **Configuración de Render:** `ConnectionStrings__DefaultConnection` debe apuntar a MySQL accesible desde Render (**no** `Server=mysql`, válido solo dentro de Compose); configurar secretos y health path `/health`. Verificar `https://TU-SERVICIO.onrender.com/health` y registrar resultado real.

## Git e higiene

En la verificación actual, `git status --short` muestra este `informe.md` como modificado. `.env`, `bin/` y `obj/` están ignorados; `.gitignore` excluye `logs/` mediante la regla `[Ll]ogs/`, confirmada con `git check-ignore`. No había `.env`, `bin/`, `obj/` ni `logs/` rastreados, y no se encontraron directorios/archivos temporales del bootstrap o login JSON en `%TEMP%`. Antes del commit, revisar el estado actualizado con `git status --short` (los cambios añadidos con `git add` aparecerán staged), además de `git diff --check` y `git diff --cached --name-only`; nunca incluir `.env`, logs, builds ni secretos.

**Pendiente externo:** confirmar/publicar la imagen pública en Docker Hub y desplegar Render si corresponde. No se inventan nombres ni URLs.
