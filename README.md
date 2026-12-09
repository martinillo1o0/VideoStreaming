# BackendVideo — Web API de plataforma de videos

Proyecto académico de ASP.NET Core .NET 10 y Entity Framework Core con SQL Server. Administra cuentas, perfiles de creadores, registros de videos, perfiles secundarios menores de edad y métodos de pago de demostración. El alcance es CRUD y aplicación de los temas de clase, no una plataforma de streaming ni un procesador de pagos.

## Modelo de datos

```mermaid
erDiagram
    USUARIOS ||--o| CREADORESCONTENIDO : tiene
    CREADORESCONTENIDO ||--o{ VIDEOS : publica
    USUARIOS ||--o{ TARJETASPAGO : registra
    USUARIOS ||--o{ USUARIOSMENOREDAD : supervisa
```

| Tabla SQL Server | Campos |
|---|---|
| Usuarios | UsuarioId (PK), Nombres, Apellidos, FechaNacimiento, Correo (único), ContrasenaHash, Ubicacion |
| CreadoresContenido | CreadorContenidoId (PK), UsuarioId (FK única), Imagen (opcional) |
| Videos | VideoId (PK), Titulo, Descripcion, Imagen (opcional), FechaSubida (UTC, automática), MayorEdad (bool), CreadorContenidoId (FK) |
| TarjetasPago | TarjetaPagoId (PK), NombreTitular, NumeroTarjeta (solo 4 dígitos ficticios), TipoTarjeta, UsuarioId (FK) |
| UsuariosMenorEdad | UsuarioMenorEdadId (PK), Nombre, Apellidos, FechaCumpleanos, UsuarioId (FK) |

Un usuario puede convertirse en creador con la misma cuenta; el DTO del creador devuelve nombre, apellidos y fecha de nacimiento desde Usuarios para evitar duplicados. Una tarjeta pertenece a la cuenta, no a un video. Los perfiles menores pertenecen al adulto responsable. Las claves primarias son identidades. La eliminación de un registro con dependencias se restringe (400): elimina primero sus dependencias.

Los números de tarjeta son únicamente cuatro dígitos ficticios; no se aceptan números completos ni se almacena CVV. No hay transacciones ni retiro de dinero. No utilizar datos financieros ni personales reales. Las contraseñas se guardan como hash, nunca salen en un DTO. El correo es único. La fecha de nacimiento de una cuenta se establece al registrarse y no puede modificarse por este CRUD, para impedir que un menor se quite la restricción de edad.

## Requisitos previos

- SDK .NET 10.
- SQL Server iniciado (puerto TCP 1433 si utilizas el servidor local de este proyecto). La base de datos nueva se llama BackendVideoExtra; no se modifica la base de datos del proyecto de clase.
- Postman y Python 3 o Live Server (solo para la prueba CORS).
- Opcional en VS Code: C# Dev Kit (`ms-dotnettools.csdevkit`), SQL Server (`ms-mssql.mssql`), Live Server (`ritwickdey.LiveServer`).

## Ejecutar (PowerShell, dentro de BackendVideo)

```powershell
dotnet --version
dotnet restore
dotnet tool restore
dotnet build
dotnet dev-certs https --trust
$jwtKey = [Convert]::ToHexString([System.Security.Cryptography.RandomNumberGenerator]::GetBytes(32))
dotnet user-secrets set "Jwt:Key" "$jwtKey"
```

Los paquetes requeridos están especificados en Backend.csproj. dotnet restore los descarga; dotnet tool restore instala EF CLI desde dotnet-tools.json.

La cadena predeterminada en appsettings.json usa autenticación integrada de Windows contra localhost,1433. Si la instancia SQL Server requiere autenticación SQL o un nombre distinto, sobrescribe esa configuración mediante User Secrets. No guardes el usuario o contraseña del servidor en el repositorio.

```powershell
# Ejemplo: sustituir por la instancia correcta, sin escribir credenciales en el código.
dotnet user-secrets set "ConnectionStrings:VideoConnection" "Server=localhost,1433;Database=BackendVideoExtra;User Id=TU_USUARIO;Password=TU_PASSWORD;TrustServerCertificate=True"
```

La migración inicial ya está incluida y fue creada con `dotnet ef migrations add InitDb`. **No crees de nuevo InitDb**. Aplica la migración al servidor local:

```powershell
dotnet ef migrations list
dotnet ef database update
dotnet run --launch-profile https
```

Solo si modificas los modelos en el futuro usa `dotnet ef migrations add NombreDelCambio` y `dotnet ef database update`.

API: https://localhost:7190 | HTTP: http://localhost:5050 (redirección HTTPS).

OpenAPI (desarrollo): https://localhost:7190/openapi/v1.json

## Endpoints

Todos los controladores siguen la estructura Controller → Service → Repository del proyecto base. Hay un DTO de salida, uno de inserción y otro de actualización por entidad. Los repositorios implementan IRepository<TEntity> y los servicios ICommonService<T, TI, TU>. Se emplean validadores independientes para POST y PUT. Se comprueba existencia de FK con MustAsync y se valida la propiedad de las relaciones en servicios.

| Recurso | Ruta base |
|---|---|
| Usuario | /api/Usuario |
| CreadorContenido | /api/CreadorContenido |
| Video | /api/Video |
| TarjetaPago | /api/TarjetaPago |
| UsuarioMenorEdad | /api/UsuarioMenorEdad |

Para cada recurso: GET lista (200), GET /{id} (200 o 404), POST (201 con Location o 400), PUT /{id} (200, 400 o 404), DELETE /{id} (200, 400 o 404). No se retorna ninguna entidad desde un controlador.

Otros endpoints:
- POST /api/Auth/login: correo, contrasena y opcionalmente menorId; obtiene JWT.
- GET /api/Pais: consumo de Nager.Date (AvailableCountries) con HttpClient, AddHttpClient, BaseAddress de appsettings.json y JsonSerializer. Puede responder 502 si el proveedor falla.
- GET /openapi/v1.json en modo Development.

## Seguridad y restricción de edad

El registro (POST /api/Usuario) es anónimo. El login emplea credenciales registradas y devuelve un JWT firmado. La clave se proporciona mediante User Secrets o Jwt__Key (variable de entorno); issuer, audience y vigencia están en appsettings.json. Se utiliza [Authorize] y se aplica la política CuentaPrincipal a los CRUD de recursos privados y escritura de videos. Los GET de usuarios, creadores, tarjetas y perfiles menores se limitan a la cuenta autenticada. La lista de videos es visible para cuentas autenticadas, pero solo el propietario del creador puede modificar sus videos.

Con MayorEdad = true un video es para mayores de 18 años. Se calcula la edad de la cuenta a partir de FechaNacimiento. El menor directo o el perfil secundario no reciben el video en GET lista ni GET por id (404). Para probar un perfil secundario, el adulto inicia sesión incluyendo menorId; el JWT identifica ese perfil y no permite mutaciones ni CRUD de datos privados. El adulto debe conservar su contraseña y su propio token; no compartirlos con el perfil menor. No se comprueba documentalmente la identidad o edad (simulación académica). FechaSubida se genera en el servidor, nunca desde el cliente.

## Inyección de dependencias

- Singleton: IPasswordHasher<Usuario> (sin estado por usuario; una instancia compartida).
- Scoped: repositorios, DbContext, validadores, AuthService y SesionService (una instancia por petición).
- Keyed Scoped: los cinco servicios CRUD; AddKeyedScoped en Program.cs e inyección [FromKeyedServices] en los controladores.
- Transient: ApiErrorFilter y el cliente tipado IPaisService creado por AddHttpClient (nueva instancia cuando se resuelven).

## Postman

1. Importar la [colección de Postman](Pruebas/PruebasPostman%20-%20Proyecto%20Video.postman_collection.json).
2. Con HTTPS iniciado, ejecutar la colección en el Runner en el orden establecido. No se necesita un environment externo: las variables están en la colección. La primera prueba de registro crea un correo ficticio único.
3. El login guarda automáticamente el token; POST de cada entidad guarda el ID. La colección contiene casos 200, 201, 400, 404, 401 y 403 y las pruebas de edad, FK, CORS y API externa.
4. Al final elimina únicamente los registros de la ejecución (en orden de dependencias). Si quieres conservarlos para la exposición, ejecuta hasta la carpeta 08.
5. Si Postman no confía en tu certificado de desarrollo, primero confía en el certificado HTTPS. Solo para localhost y pruebas de desarrollo puede desactivarse la verificación SSL temporalmente, nunca en producción.

## Demostración CORS antes y después

La política PermitirFrontend tiene WithOrigins, y se coloca entre UseHttpsRedirection y UseAuthorization. appsettings.json permite http://localhost:5501, pero no http://localhost:5500.

En Postman, ejecuta carpeta 01: el GET desde origen no permitido puede devolver HTTP 200, pero no incluye Access-Control-Allow-Origin. El permitido incluye Access-Control-Allow-Origin: http://localhost:5501; las solicitudes OPTIONS muestran el preflight. Postman no aplica las restricciones CORS del navegador.

Con el backend iniciado, abre dos terminales dentro de BackendVideo y ejecuta:

```powershell
python -m http.server 5500 --bind localhost --directory Frontend
```

```powershell
python -m http.server 5501 --bind localhost --directory Frontend
```

Abre http://localhost:5500 y http://localhost:5501 en el navegador, pulsa Enviar solicitud. El origen 5500 será bloqueado; el 5501 podrá leer la respuesta. En DevTools → Network, comprueba los encabezados de respuesta y las solicitudes OPTIONS con la opción POST de datos vacíos. La comparación muestra el estado antes y después de permitir un origen, sin usar AllowAnyOrigin.

Si no tienes Python instalado, puedes usar la extensión Live Server de Visual Studio Code:

1. Abre `Frontend/index.html` con Open with Live Server.
2. Realiza la prueba en `http://localhost:5500/Frontend/index.html` (origen no permitido).
3. Detén Live Server y cambia Live Server Settings: Port a 5501.
4. Reinicia Live Server y realiza la prueba en `http://localhost:5501/Frontend/index.html` (origen permitido). Si abriste directamente la carpeta Frontend como espacio de trabajo, utiliza `/index.html` en lugar de `/Frontend/index.html`.

Utiliza `localhost` en ambas pruebas, ya que `127.0.0.1` constituye un origen distinto.

## Puertos

```powershell
Get-Content .\Properties\launchSettings.json
netstat -ano | findstr LISTENING
Get-NetTCPConnection -State Listen -LocalPort 5050,7190,1433,5500,5501
netstat -ano | findstr :5050
netstat -ano | findstr :7190
```

El proyecto de clase tiene TCP 5044 y 7186 en su launchSettings.json. El nuevo utiliza 5050 y 7190; el frontend usa 5500/5501. Una escucha UDP en 5050 no impide que Kestrel utilice TCP 5050. SQL Server puede atender varias bases de datos mediante su mismo puerto 1433.

## Evidencias de pruebas

Capturas de las pruebas realizadas en SQL Server, Postman/Newman y el frontend de simulación. Las imágenes se encuentran en la carpeta `Pruebas/` del repositorio.

### Base de datos

**Tablas del proyecto en SQL Server**

![Tablas del proyecto en SQL Server](Pruebas/Capturas/BaseDatos.png)

**POST — Registrar usuario**

![POST — Registrar usuario](Pruebas/Capturas/CrearUsuario.png)

**GET — Consultar lista de usuarios**

![GET — Consultar lista de usuarios](Pruebas/Capturas/GetAllUsuarios.png)

**GET — Consultar usuario por ID**

![GET — Consultar usuario por ID](Pruebas/Capturas/GetUsuarioByID.png)

**PUT — Actualizar usuario**

![PUT — Actualizar usuario](Pruebas/Capturas/UpdateUsuario.png)

### Creador de contenido

**POST — Crear perfil de creador de contenido**

![POST — Crear perfil de creador de contenido](Pruebas/Capturas/CrearCreadorContenido.png)

**GET — Consultar creadores de contenido**

![GET — Consultar creadores de contenido](Pruebas/Capturas/VerCreadoresContenido.png)

### Videos

**POST — Registrar video**

![POST — Registrar video](Pruebas/Capturas/CrearVideo.png)

**GET — Consultar videos**

![GET — Consultar videos](Pruebas/Capturas/VerVideos.png)

### Tarjetas de pago

**POST — Registrar tarjeta de demostración**

![POST — Registrar tarjeta de demostración](Pruebas/Capturas/CrearTarjeta.png)

**GET — Consultar tarjetas de pago**

![GET — Consultar tarjetas de pago](Pruebas/Capturas/VerTarjetas.png)

### Usuarios menores de edad

**POST — Registrar perfil menor de edad**

![POST — Registrar perfil menor de edad](Pruebas/Capturas/CrearMenorEdad.png)

**GET — Consultar perfiles menores de edad**

![GET — Consultar perfiles menores de edad](Pruebas/Capturas/VerMenorEdad.png)

### Restricción de edad

**Consulta de videos desde un perfil menor de edad**

![Consulta de videos desde un perfil menor de edad](Pruebas/Capturas/MenorNoPuedeVerTodoLosCOntenidos.png)

### CORS — Frontend de simulación

**Antes: origen no permitido (puerto 5500).** El navegador bloquea el acceso a la respuesta.

![CORS antes: origen no permitido](Pruebas/Capturas/01-CORS-antes.png)

**Después: origen permitido (puerto 5501).** El navegador permite leer la respuesta HTTP 200 de OpenAPI.

![CORS después: origen permitido](Pruebas/Capturas/02-CORS-despues.png)

### CORS — Encabezados HTTP

Evidencia de la ejecución de la colección de Postman mediante Newman. Se comparan los encabezados de las solicitudes GET y OPTIONS para los orígenes permitido y no permitido.

![Encabezados CORS registrados por Newman](Pruebas/Capturas/03-Newman-headers-CORS.png)

### Resultados de pruebas HTTP

El reporte de Newman registra 54 solicitudes ejecutadas, 67 verificaciones y 0 fallos. Incluye operaciones CRUD, casos de error por entidad, validación de claves foráneas, autenticación JWT, restricción por edad y consumo de la API externa.

![Resultados y códigos HTTP registrados por Newman](Pruebas/Capturas/04-Newman-codigos-HTTP.png)

## Repositorio Git

El proyecto es autocontenido, sin bin ni obj. Desde la carpeta BackendVideo, para crear un repositorio propio:

```powershell
git init
git add .
git commit -m "Proyecto académico BackendVideo"
git branch -M main
git remote add origin URL_DE_TU_REPOSITORIO
git push -u origin main
```

No es necesario incluir credenciales ni claves en Git. Las evidencias disponibles están en la carpeta `Pruebas/`, junto con la colección de Postman.
