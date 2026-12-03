# Declaración de Uso de Inteligencia Artificial
## 1. Resolución de Errores e Incidencias Técnicas(gemini)

Se utilizó la asistencia de IA para diagnosticar, depurar y resolver las siguientes incidencias técnicas durante el desarrollo:

- **Bloqueo en Ejecución de Migraciones (`dotnet ef database update`):** Solución a los fallos de compilación y carga de ensamblados durante las migraciones automáticas de Entity Framework Core mediante el script SQL directo sobre MySQL
- **Fallo de Compilación y Ejecución (`dotnet run` / Error `0x800711C7`):** Diagnóstico y solución del bloqueo de seguridad de Windows App Control 
`Catalogo_Galactico_api.dll` mediante la liberación de firmas con `Unblock-File` en PowerShell y la ejecución directa del binario con el runtime de .NET (`dotnet bin/...`).
- **Error 500 Internal Server Error (Enum Mapping Mismatch):** Identificación y corrección de la discrepancia de tipos entre los valores de texto introducidos en MySQL y el mapeo `enum Faccion` en C#.

---

## 2. Estructuración de Documentación

Se utilizó la asistencia de IA para la organización, redacción y estructuración técnica de la documentación del proyecto:

- Redacción estructurada del archivo `README.md`, incluyendo los requisitos previos, inicialización del servicio en Windows 

---

## 3. Autenticación y propiedad de recursos

Se utilizó la asistencia de IA para integrar autenticación JWT, proteger las rutas de personajes y cuentas, y comprobar que el propietario o un administrador acceda a cada recurso. El rol `Administrador` se valida con el mismo valor emitido en el claim `role` del token. Las cuentas nuevas reciben el rol `Usuario`, y la propiedad de cada personaje se obtiene del claim de identidad, no del request.