# App · Aca Programación Avanzada

Aplicación de escritorio **Windows Forms (.NET 10)** organizada en **3 capas**, desarrollada como proyecto académico de *Programación Avanzada*.

> Estado actual: **login, consulta de inventario y registro de ingresos**. La solución compila. El inicio de sesión autentica contra MariaDB con BCrypt y bloqueo por intentos fallidos; `MainFrm` muestra el inventario por bodega y abre el formulario de ingreso, que registra el movimiento y actualiza el stock. Pendiente: CRUD de catálogos (productos, bodegas, categorías), salidas y ajustes de inventario, gestión de usuarios y permisos por rol.

---

## Tecnologías

| Elemento | Versión / detalle |
|---|---|
| Lenguaje | C# (Nullable e ImplicitUsings habilitados) |
| Framework | .NET 10 — `net10.0-windows` |
| UI | Windows Forms |
| IDE | Visual Studio 2022 (17.13+) / 2026, o VS Code |
| Acceso a datos | MySqlConnector 3.0.0 (MariaDB / MySQL) |
| Hash de contraseñas | BCrypt.Net-Next 4.2.0 |
| Configuración | DotNetEnv 3.2.0 (carga del archivo `.env` en desarrollo) |
| Control de versiones | Git + GitHub |

## Requisitos

- Windows 10 u 11
- [.NET SDK 10.0 o superior](https://dotnet.microsoft.com/download) (probado con 11.0.100)
- Opcional: Visual Studio con la carga de trabajo **Desarrollo de escritorio de .NET**

Verificar la instalación:

```bash
dotnet --version
```

## Cómo empezar

```bash
# 1. Clonar el repositorio
git clone https://github.com/Jase003/acaProgramacionAvanzada.git
cd acaProgramacionAvanzada

# 2. Configurar la cadena de conexión (ver sección "Base de datos")
cp .env.example .env
# editar .env con tus credenciales

# 3. Compilar
dotnet build App/App.csproj

# 4. Ejecutar
dotnet run --project App/App.csproj
```

También puedes abrir `App.slnx` directamente en Visual Studio y presionar **F5**.

---

## Paquetes NuGet

| Paquete | Versión | Uso |
|---|---|---|
| `MySqlConnector` | 3.0.0 | Conexión y consultas a la base de datos MariaDB / MySQL |
| `BCrypt.Net-Next` | 4.2.0 | Hash y verificación de contraseñas con BCrypt |
| `DotNetEnv` | 3.2.0 | Carga de variables de entorno desde `.env` en desarrollo |

Se instalan con:

```bash
dotnet add App/App.csproj package MySqlConnector
dotnet add App/App.csproj package BCrypt.Net-Next
dotnet add App/App.csproj package DotNetEnv
```

## Base de datos

- **Motor:** MariaDB 11.8.9 (protocolo MySQL, InnoDB)
- **Base de datos:** `u441937558_Inventario`
- **Tablas:** `Usuarios`, `Roles`, `Permisos`, `RolPermisos`, `Bodegas`, `Categorias`, `Productos`, `InventarioBodega`, `Movimientos`
- Las contraseñas de `Usuarios.PasswordHash` están almacenadas con **BCrypt** (`$2a$...`).

La cadena de conexión **no se guarda en el repositorio**. `ConexionMySql` la lee de la variable de entorno `APP_DB_CONNECTION`, y `Program.cs` solo carga el archivo `.env` cuando esa variable no existe todavía.

### Opción A — archivo `.env` (desarrollo)

```bash
# en la raíz de la solución, junto a App.slnx
cp .env.example .env
```

```ini
APP_DB_CONNECTION=Server=HOST;Port=3306;Database=u441937558_Inventario;User ID=USUARIO;Password=CONTRASEÑA;SslMode=Preferred;ConnectionTimeout=10;
```

`.env` está en `.gitignore`; `.env.example` sí se versiona como plantilla sin credenciales.

### Opción B — variable del sistema (producción)

```powershell
$env:APP_DB_CONNECTION = "Server=HOST;Port=3306;Database=u441937558_Inventario;User ID=USUARIO;Password=CONTRASEÑA;SslMode=Preferred;ConnectionTimeout=10;"
```

Cuando la variable ya existe en el entorno, el `.env` se ignora: así una credencial de producción nunca es sobrescrita por un archivo local.

> ⚠️ No subas credenciales al repositorio. Cada integrante configura la suya.

---

## Estructura del repositorio

```
acaProgramacionAvanzada/
├── App.slnx                        Solución de Visual Studio
├── .env.example                    Plantilla de la cadena de conexión
├── .gitignore                      Exclusiones de bin/, obj/, .vs/, .env, etc.
├── README.md                       Este archivo
└── App/                            Proyecto WinForms
    ├── App.csproj                  Configuración del proyecto
    ├── Program.cs                  Punto de entrada y composition root
    ├── Icon.ico                    Icono de la aplicación
    ├── Properties/                 Recursos del proyecto
    ├── Presentacion/               Capa de presentación (UI)
    │   ├── Formularios/            LoginFrm, MainFrm, IngresoFrm
    │   └── Controles/              UserControls personalizados
    ├── Negocio/                    Capa de lógica de negocio (BLL)
    │   ├── Servicios/              Casos de uso / servicios
    │   └── Interfaces/             Contratos de negocio
    ├── Datos/                      Capa de acceso a datos (DAL)
    │   ├── Repositorios/           Implementaciones (BD, API, archivos)
    │   ├── Interfaces/             Contratos de repositorios
    │   └── Contexto/               Conexión / DbContext
    ├── Entidades/                  Modelos y DTOs compartidos
    └── Comun/                      Código transversal
        ├── Utilidades/             Helpers, extensiones, logs
        └── Constantes/             Constantes y enumeraciones
```

---

## Arquitectura en 3 capas

```
Presentación  ──►  Negocio  ──►  Datos
      │                              │
      └────────►  Entidades  ◄───────┘   (modelos compartidos)
```

### Reglas de dependencia

| Capa | Puede usar | NO debe usar |
|---|---|---|
| `Presentacion` | `Negocio`, `Entidades`, `Comun` | `Datos` |
| `Negocio` | `Datos` (solo interfaces), `Entidades`, `Comun` | `Presentacion` |
| `Datos` | `Entidades`, `Comun` | `Presentacion`, `Negocio` |
| `Entidades` | `Comun` | todo lo demás |

### Flujo típico de una operación

1. **Presentación**: el formulario recoge los datos y llama a un servicio de `Negocio`.
2. **Negocio**: valida las reglas y llama a un repositorio de `Datos` a través de su interfaz.
3. **Datos**: ejecuta la consulta (SQL, API, archivo…) y devuelve entidades.
4. La respuesta sube por las mismas capas hasta la UI.

### Convención de nombres

Los *namespaces* siguen la estructura de carpetas:

```csharp
namespace App.Presentacion.Formularios;
namespace App.Negocio.Servicios;
namespace App.Datos.Repositorios;
namespace App.Entidades;
```

---

## Formularios actuales

| Formulario | Archivo | Descripción |
|---|---|---|
| `LoginFrm` | `Presentacion/Formularios/LoginFrm.cs` | Inicio de sesión: valida campos, muestra error genérico y abre la ventana principal con el usuario autenticado |
| `MainFrm` | `Presentacion/Formularios/MainFrm.cs` | Ventana principal: título con nombre y rol, `DataGridView` con el inventario y botón **Registrar ingreso** |
| `IngresoFrm` | `Presentacion/Formularios/IngresoFrm.cs` | Registro de entrada de mercancía: elige bodega y producto, indica cantidad y observación |

### Flujo de arranque

```
Program.cs (composition root)
  ├─ AutenticacionServicio(UsuarioRepositorio)
  ├─ IngresoServicio(ProductoRepositorio, BodegaRepositorio, MovimientoRepositorio)
  ├─ InventarioServicio(InventarioRepositorio)
  └─ LoginFrm(autenticación, usuario => new MainFrm(usuario, ingreso, inventario))
```

`Program.cs` es el único punto que instancia implementaciones de `Datos`; `Presentacion` solo conoce interfaces de `Negocio`. El login recibe una `Func<Usuario, Form>` para crear la ventana principal sin referenciarla directamente.

### Flujo de inicio de sesión

1. `LoginFrm` llama a `IAutenticacionServicio.IniciarSesionAsync`.
2. `AutenticacionServicio` valida campos, revisa el bloqueo por intentos y consulta el usuario.
3. `UsuarioRepositorio` ejecuta la consulta parametrizada con `JOIN Roles`.
4. El servicio verifica el hash con `BCrypt.Verify` y devuelve `ResultadoLogin`.
5. Si es correcto, se abre `MainFrm`; si no, se muestra un mensaje genérico y se limpia la contraseña.

### Flujo de ingreso de mercancía

1. `MainFrm` abre `IngresoFrm` con el usuario autenticado.
2. `IngresoFrm` carga bodegas y productos activos desde `IIngresoServicio`.
3. Al guardar, `IngresoServicio` valida bodega, producto, cantidad (positiva, 2 decimales, máximo `decimal(10,2)`) y observación (255 caracteres).
4. `MovimientoRepositorio` abre una transacción: inserta en `Movimientos` y suma el stock en `InventarioBodega` con `ON DUPLICATE KEY UPDATE`. Si algo falla, hace `ROLLBACK` y no queda ni movimiento ni stock.
5. El inventario del `DataGridView` se recarga al abrir `MainFrm`.

## Icono de la aplicación

`App/Icon.ico` se aplica en:

- **Ejecutable** (`<ApplicationIcon>` en `App.csproj`): Explorador de Windows y accesos directos.
- **Formularios** (propiedad `$this.Icon` en los `.resx`): barra de título, barra de tareas y Alt+Tab.

> El `.ico` actual tiene un solo tamaño (32×32). Para máxima nitidez en cualquier escala de DPI conviene incluir 16, 24, 32, 48, 64 y 256 px.

---

## Trabajo en equipo

### Flujo con ramas y Pull Requests

```bash
# 1. Actualizar main
git checkout main
git pull

# 2. Crear una rama para tu tarea
git checkout -b feature/nombre-de-la-tarea

# 3. Trabajar y confirmar cambios
git add .
git commit -m "Describe el cambio"
git push -u origin feature/nombre-de-la-tarea

# 4. Abrir un Pull Request en GitHub y pedir revisión
```

- **No** hacer `push` directo a `main` sin revisión.
- Cada compañero debe ser **colaborador** del repositorio con permiso *Write* para poder subir ramas.
- Mantener los commits pequeños y con mensajes claros.

### Convenciones del repositorio

- Las carpetas vacías contienen un archivo **`.gitkeep`** porque Git no versiona directorios vacíos. Se puede borrar cuando la carpeta tenga código real.
- **No** se versionan `bin/`, `obj/`, `.vs/`, `*.user`, `.env`, `*.datasource`, `PublishProfiles/` ni `App/Resources/` (ver `.gitignore`).
- Los archivos de configuración personal del IDE quedan fuera del repositorio.
- Solo se suben archivos que afectan la funcionalidad: código, `.csproj`/`.slnx`, recursos usados por los formularios y la plantilla `.env.example`.

---

## Seguridad implementada

| Control | Dónde |
|---|---|
| SQL parametrizado (`@param`) en todas las consultas | `Datos/Repositorios/*` |
| Contraseñas con hash BCrypt y verificación `BCrypt.Verify` | `AutenticacionServicio` |
| Mensaje genérico ante credenciales inválidas (no revela si el usuario existe) | `AutenticacionServicio` |
| Bloqueo de 5 intentos fallidos por 5 minutos | `AutenticacionServicio` |
| Validación de reglas en negocio, no solo en la UI | `AutenticacionServicio`, `IngresoServicio` |
| Credenciales fuera del repositorio (`.env` ignorado + variable de entorno) | `Program.cs`, `.gitignore` |
| Manejo global de excepciones (`ThreadException`, `UnhandledException`) | `Program.cs` |

> Pendiente: autorización por rol/permiso. `MainFrm` ya conoce `NombreRol`, pero todavía no restringe acciones según el rol.

---

## Notas de diseño

- La organización es **por carpetas dentro de un único proyecto**. Más adelante se puede evolucionar a proyectos de biblioteca de clases separados (`Negocio`, `Datos`, `Entidades`) para que el compilador impida dependencias cruzadas.
- El **composition root** ya está aplicado: `Program.cs` es el único lugar que instancia implementaciones de `Datos` y se las inyecta a los formularios.
- La UI recibe interfaces (`IAutenticacionServicio`, `IIngresoServicio`, `IInventarioServicio`), nunca clases concretas de `Datos`.
- Pendiente: CRUD de catálogos (productos, bodegas, categorías), salidas y ajustes de inventario, gestión de usuarios, autorización por rol y pruebas automatizadas.

---

## Enlaces

- Repositorio: https://github.com/Jase003/acaProgramacionAvanzada
