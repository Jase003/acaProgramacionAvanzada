# App · Aca Programación Avanzada

Aplicación de escritorio **Windows Forms (.NET 10)** organizada en **3 capas**, desarrollada como proyecto académico de *Programación Avanzada*.

> Estado actual: **esqueleto base con dependencias listas**. La solución compila, la estructura de capas está creada, los formularios principales existen como plantillas y ya están instalados los paquetes NuGet para la conexión a MariaDB y el hash de contraseñas. La implementación del inicio de sesión está pendiente.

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

# 2. Compilar
dotnet build App/App.csproj

# 3. Ejecutar
dotnet run --project App/App.csproj
```

También puedes abrir `App.slnx` directamente en Visual Studio y presionar **F5**.

---

## Paquetes NuGet

| Paquete | Versión | Uso |
|---|---|---|
| `MySqlConnector` | 3.0.0 | Conexión y consultas a la base de datos MariaDB / MySQL |
| `BCrypt.Net-Next` | 4.2.0 | Hash y verificación de contraseñas con BCrypt |

Se instalan con:

```bash
dotnet add App/App.csproj package MySqlConnector
dotnet add App/App.csproj package BCrypt.Net-Next
```

## Base de datos

- **Motor:** MariaDB 11.8.9 (protocolo MySQL, InnoDB)
- **Base de datos:** `u441937558_Inventario`
- **Tablas:** `Usuarios`, `Roles`, `Permisos`, `RolPermisos`, `Bodegas`, `Categorias`, `Productos`, `InventarioBodega`, `Movimientos`
- Las contraseñas de `Usuarios.PasswordHash` están almacenadas con **BCrypt** (`$2a$...`).

La cadena de conexión **no se guarda en el repositorio**. Se lee de la variable de entorno `APP_DB_CONNECTION`:

```powershell
$env:APP_DB_CONNECTION = "Server=HOST;Port=3306;Database=u441937558_Inventario;User ID=USUARIO;Password=CONTRASEÑA;SslMode=Preferred;ConnectionTimeout=10;"
```

> ⚠️ No subas credenciales al repositorio. Cada integrante configura su propia variable de entorno.

---

## Estructura del repositorio

```
acaProgramacionAvanzada/
├── App.slnx                        Solución de Visual Studio
├── .gitignore                      Exclusiones de bin/, obj/, .vs/, etc.
├── README.md                       Este archivo
└── App/                            Proyecto WinForms
    ├── App.csproj                  Configuración del proyecto
    ├── Program.cs                  Punto de entrada
    ├── Icon.ico                    Icono de la aplicación
    ├── Properties/                 Recursos del proyecto
    ├── Presentacion/               Capa de presentación (UI)
    │   ├── Formularios/            LoginFrm, MainFrm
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
| `LoginFrm` | `Presentacion/Formularios/LoginFrm.cs` | Pantalla de inicio de sesión (plantilla vacía) |
| `MainFrm` | `Presentacion/Formularios/MainFrm.cs` | Ventana principal (plantilla vacía) |

`Program.cs` inicia la aplicación con `LoginFrm`.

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
- **No** se versionan `bin/`, `obj/`, `.vs/` ni `*.user` (ver `.gitignore`).
- Los archivos de configuración personal del IDE quedan fuera del repositorio.

---

## Notas de diseño

- Esta organización es **por carpetas dentro de un único proyecto**. Más adelante se puede evolucionar a proyectos de biblioteca de clases separados (`Negocio`, `Datos`, `Entidades`) para que el compilador impida dependencias cruzadas.
- La inyección de dependencias puede añadirse en `Presentacion` como *composition root*.
- Pendiente: definir el dominio del sistema (entidades), la base de datos y la lógica de autenticación.

---

## Enlaces

- Repositorio: https://github.com/Jase003/acaProgramacionAvanzada
