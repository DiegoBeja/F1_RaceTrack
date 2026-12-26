# Contexto del Proyecto: F1_RaceTrack (`F1App`)

> **Propósito de este documento:** Dar contexto completo del estado actual, la visión y los objetivos de aprendizaje de este proyecto para poder compartirlo con otra IA (o retomarlo más adelante) y recibir recomendaciones claras sobre **cuál es el siguiente paso** y **qué conceptos estudiar/aprender ahora**.

---

## 1. Resumen y Visión del Proyecto

Este es un proyecto personal de **Fórmula 1** cuyo objetivo principal es **aprender C# y .NET** de forma práctica, evolucionando gradualmente desde una app sencilla hasta una arquitectura más completa orientada a producción.

### ¿Qué hará la aplicación?
- Consumir la **API de OpenF1** (`https://api.openf1.org/v1/`) — ya integrada parcialmente en el cliente — para mostrar información de:
  - **Inicio** (`Home`): próxima carrera y tablas de campeonatos de pilotos y constructores *(prácticamente terminada)*.
  - **Pilotos** (`Pilots`): listado y datos de pilotos *(en progreso, consume datos reales)*.
  - **Equipos / Escuderías** (`Teams`) *(pendiente)*.
  - **Calendario / Temporada** (`Schedule`) *(pendiente)*.
  - **Visualizador de carrera** (`Race Viewer`): mapa/trazado del circuito y puntos representando la posición de los pilotos *(pendiente)*.
- **Alcance actual (primera meta funcional):** Completar las vistas informativas y lograr la visualización y reproducción de **carreras pasadas (históricas)**, con los puntos de los pilotos moviéndose en el mapa.
- **Visión a futuro:** Soportar **carreras en vivo**, mostrando información y posiciones de los pilotos en el mapa en tiempo real.

---

## 2. Objetivos de Aprendizaje

Además de **C#** y **.NET**, quiero usar este proyecto como vehículo para aprender e ir aplicando progresivamente:

1. **C# y .NET** (fundamentos modernos, `async/await`, `HttpClient`, LINQ, inyección de dependencias, nullable reference types, etc.)
2. **Clean Architecture y principios SOLID**
3. **Entity Framework Core (EF Core)** (persistencia, migraciones, consultas, modelado de datos)
4. **Pruebas con xUnit** (unit tests, mocking, posiblemente integration tests)
5. **Background Services** (`IHostedService` / `BackgroundService` / workers para sincronización o ingesta de datos)
6. **Redis** (caché distribuida y/o pub/sub / estado rápido para carreras)
7. **CI/CD** (pipelines automatizados de build, test y despliegue, por ejemplo GitHub Actions)
8. **Azure App Service** (despliegue en la nube del backend/API)
9. **Kubernetes** (orquestación de contenedores para escalar/operar servicios)

> **Nota importante para quien recomiende el siguiente paso:** El proyecto ya tiene una primera base funcional consumiendo OpenF1 desde WPF, pero sigue en etapa temprana. Se busca un **aprendizaje progresivo**, construyendo bases sólidas (por ejemplo MVVM, arquitectura, pruebas, backend) antes de introducir infraestructura compleja como Redis, Azure o Kubernetes.

---

## 3. Estado Actual del Proyecto (Hasta dónde va)

**Etapa actual:** Cliente WPF funcional en su primera vista (**Home prácticamente terminada**) consumiendo datos reales de **OpenF1** directamente desde la app (sin backend propio ni MVVM todavía).

### Lo que SÍ existe hoy
- Repositorio Git limpio en `main` con 5 commits, sincronizado con `https://github.com/DiegoBeja/F1_RaceTrack.git`.
- `.gitignore` movido a la raíz del repositorio y `bin/`/`obj/` ya **no** están trackeados en Git.
- Proyecto WPF `F1App/F1App.csproj` (`net11.0-windows`, sin paquetes NuGet externos) + archivo `F1App/F1slnx.slnx` (aún vacío).
- **Rediseño visual editorial claro** en `MainWindow.xaml`, `App.xaml` y `HomePage.xaml`:
  - Paleta clara: fondo `#F6F5F2`, tarjetas blancas `#FFFFFF` con borde `#E5E3DD`, texto `#141416` y acento rojo F1 `#E10600`.
  - Header de `64px` con marca `F1` a la izquierda y navegación central con `RadioButton` estilizados (`NavTabStyle` con subrayado rojo activo) en `App.xaml`.
  - Navegación centralizada en `MainWindow.xaml.cs` mediante `Nav_Click` y `Tag`.
- **Integración inicial con la API de OpenF1** (`F1App/Services/OpenF1Service.cs`):
  - `GetDriversAsync(int sessionKey)` → `/v1/drivers?session_key={sessionKey}`
  - `GetNextRaceAsync(int year)` → `/v1/meetings?year={year}` (filtra por `DateStart > DateTime.UtcNow` y toma la más próxima)
  - `GetDriverStandingsAsync(int raceSessionKey)` → consulta `championship_drivers` y `drivers` en paralelo con `Task.WhenAll`, cruza por `driver_number`, ordena por `PositionCurrent` y mapea nombre, puntos y `HeadShotUrl`.
  - `GetTeamStandingsAsync(int raceSessionKey)` → `/v1/championship_teams?session_key={raceSessionKey}` ordenado por `PositionCurrent`.
- **DTOs y modelo de presentación** (`F1App/Models/HomeDTO.cs`):
  - `DriverDTO` (incluye `HeadShotUrl` mapeado a `headshot_url`)
  - `MeetingDTO` (incluye `CircuitShortName` mapeado a `circuit_short_name`)
  - `DriverChampionshipDTO` (`PointsCurrent` como `double`)
  - `TeamChampionshipDTO` (`PointsCurrent` como `double`)
  - `StandingItem` (`Position`, `Name`, `Points`, `PhotoUrl`)
- **`HomePage` prácticamente terminada** (`Views/HomePage.xaml` y `.xaml.cs`):
  - Tarjeta de **Próxima carrera** (nombre, circuito, fecha/hora local o mensaje de temporada finalizada).
  - Tabla de **Campeonato de Pilotos** con posición en rojo, **foto circular del piloto** (`Ellipse` + `ImageBrush` con `PhotoUrl`), nombre y puntos.
  - Tabla de **Campeonato de Constructores** con posición en rojo, nombre y puntos.
- **`PilotsPage` iniciada** (`Views/PilotsPage.xaml` y `.xaml.cs`):
  - Ya consume `GetDriversAsync(9158)` y muestra los pilotos en un `ListView` con número, nombre y equipo.
  - Todavía usa el **tema oscuro anterior** (tarjetas `#1F1F2B`, título blanco sin fondo oscuro de página) y aún no muestra foto del piloto.
- **3 páginas placeholder** aún sin implementar: `TeamsPages`, `SchedulePage`, `RaceViewer`.

### Lo que NO existe todavía
- No hay patrón **MVVM** (ni ViewModels, ni `ICommand`, ni `INotifyPropertyChanged`); toda la lógica sigue en code-behind.
- No hay inyección de dependencias (`IServiceCollection`) ni `IHttpClientFactory` (cada página instancia `new OpenF1Service()` con su propio `HttpClient`).
- No hay manejo de errores HTTP/red ni indicadores de carga/reintento consistentes.
- No hay interfaces ni capas de **Clean Architecture** (todo vive dentro de `F1App`).
- No hay backend / Web API (**ASP.NET Core**).
- No hay base de datos ni **Entity Framework Core**.
- No hay proyecto de pruebas ni **xUnit**.
- No hay **Background Services**.
- No hay **Redis**.
- No hay **Dockerfile**, manifiestos de **Kubernetes**, configuración de **Azure App Service**, ni pipelines de **CI/CD**.
- No hay lógica de mapa, trazado de circuitos ni reproducción de carreras pasadas o en vivo.

---

## 4. Estructura Actual del Repositorio

```text
F1-project/
├── .gitignore
├── PROJECT_CONTEXT.md
└── F1App/
    ├── App.xaml                   (estilos NavTabStyle, HeaderIconButtonStyle)
    ├── App.xaml.cs
    ├── AssemblyInfo.cs
    ├── F1App.csproj
    ├── F1slnx.slnx                (vacío, aún no referencia F1App.csproj)
    ├── MainWindow.xaml            (header editorial claro + Frame ContentView)
    ├── MainWindow.xaml.cs         (Nav_Click + handlers antiguos sin usar)
    ├── Models/
    │   └── HomeDTO.cs             (DriverDTO, MeetingDTO, DriverChampionshipDTO, TeamChampionshipDTO, StandingItem)
    ├── Resources/                 (carpeta vacía)
    ├── Services/
    │   └── OpenF1Service.cs       (cliente HttpClient hacia https://api.openf1.org/v1/)
    └── Views/
        ├── HomePage.xaml          (prácticamente terminada: próxima carrera + standings con fotos)
        ├── HomePage.xaml.cs       (carga datos con year=2026 y raceSessionKey=9839)
        ├── PilotsPage.xaml        (lista básica de pilotos, tema oscuro anterior, sin foto)
        ├── PilotsPage.xaml.cs     (carga GetDriversAsync(9158))
        ├── RaceViewer.xaml        (placeholder)
        ├── RaceViewer.xaml.cs
        ├── SchedulePage.xaml      (placeholder)
        ├── SchedulePage.xaml.cs
        ├── TeamsPages.xaml        (placeholder)
        └── TeamsPages.xaml.cs
```

### Configuración técnica actual (`F1App/F1App.csproj`)
- **SDK:** `Microsoft.NET.Sdk`
- **OutputType:** `WinExe`
- **TargetFramework:** `net11.0-windows`
- **UseWPF:** `true`
- **Nullable:** `enable`
- **ImplicitUsings:** `enable`
- **Paquetes NuGet:** ninguno

### Estado de Git
- **Rama actual:** `main` (working tree limpio).
- **Remoto:** `https://github.com/DiegoBeja/F1_RaceTrack.git`
- **Commits recientes:**
  - `dff1b96` — *Pilots pictures in home page*
  - `f32bc44` — *Home page*
  - `62274f7` — *First api request*
  - `0aa8103` — *Context file*
  - `0b3cf34` — *Initial commit*

---

## 5. Observaciones Técnicas y Deuda Actual

Detalles concretos detectados en el código actual que conviene atender pronto (son excelentes oportunidades de aprendizaje/limpieza):

1. **Variable duplicada en `OpenF1Service.cs` (`GetDriverStandingsAsync`):**
   - Línea 39 declara `var driver = (await driverTask).ToDictionary(d => d.DriverNumber, d => d.FullName);` (sin usar) y línea 44 declara `out var driver` dentro de `.Select(...)` (shadowing de variable local en C# / error `CS0136`, además de crear dos diccionarios de la misma lista).
   - `PhotoUrl` se asigna a `string.Empty` cuando `HeadShotUrl` es `null`; conviene usar `string?` (`null` en lugar de `""`) o manejar un fallback en XAML para evitar errores de binding en WPF cuando un piloto no tiene foto.
2. **IDs y año hardcodeados:**
   - `HomePage.xaml.cs` tiene `year = 2026` y `raceSessionKey = 9839` fijos en código.
   - `PilotsPage.xaml.cs` tiene `sessionKey = 9158` fijo en código.
   - Falta obtener dinámicamente la sesión/carrera más reciente o permitir al usuario elegir temporada/sesión.
3. **Sin manejo de errores de red ni `HttpClient` compartido:**
   - Cada página crea `new OpenF1Service()`, lo que crea un nuevo `HttpClient` por instancia cada vez que se navega.
   - Tampoco hay `try/catch`, timeouts ni estado visual de error si OpenF1 tarda o devuelve 429/500 o no hay internet.
4. **Inconsistencia visual entre `HomePage` y `PilotsPage`:**
   - `MainWindow` y `HomePage` ya usan el nuevo diseño editorial claro (`#F6F5F2` / `#FFFFFF`), mientras que `PilotsPage` mantiene texto blanco y tarjetas oscuras (`#1F1F2B`) de la versión anterior.
5. **Restos de refactor / código sin usar:**
   - `MainWindow.xaml.cs`: los handlers antiguos `Home_Click`, `Pilots_Click`, `Teams_Click`, `Schedule_Click` y `RaceViewer_Click` ya no se usan tras migrar a `Nav_Click`.
   - `MainWindow.xaml`: queda una tercera columna `Auto` sin contenido en el `Grid` del header tras quitar los botones derechos.
   - `App.xaml`: el estilo `HeaderIconButtonStyle` y el namespace `xmlns:local="clr-namespace:F1App.Views"` ya no se usan.
   - `HomePage.xaml.cs`: `GoPilots_Click` sigue sin estar enlazado a ningún botón.
   - Todos los `.xaml.cs` en `Views/` conservan el comentario XML de plantilla `/// <summary> Interaction logic for MainWindow.xaml </summary>`.
   - `TeamsPages.xaml(.cs)` está en plural a diferencia del resto de páginas (`HomePage`, `PilotsPage`, `SchedulePage`).
6. **`F1slnx.slnx` vacío:** El archivo de solución dentro de `F1App/` no referencia `F1App.csproj`. Conviene colocar un `.sln` / `.slnx` en la raíz del repositorio en cuanto se agreguen más proyectos (backend API, Domain/Application/Infrastructure, tests con xUnit).
7. **TargetFramework (`net11.0-windows`):** El cliente es WPF sobre Windows (`net11.0-windows`). Cuando se cree el backend ASP.NET Core para Azure App Service / Kubernetes / Redis, conviene considerar un proyecto separado (y evaluar LTS vs `net11.0` según soporte de nube/contenedores).
8. **Detalles de DTOs:** `HomeDTO.cs` concentra 5 clases (`DriverDTO`, `MeetingDTO`, `DriverChampionshipDTO`, `TeamChampionshipDTO`, `StandingItem`); al crecer conviene separar DTOs de API de modelos de dominio y vista. Además `OpenF1Service.cs` depende de `System.Net.Http.Json` por implicit usings/SDK; conviene tenerlo claro al mover servicios a una biblioteca de clases.

---

## 6. Decisiones Arquitectónicas Abiertas

Al planear los siguientes pasos, todavía falta decidir:

- **¿Cuándo introducir el backend ASP.NET Core?** Ya se consume OpenF1 directamente desde WPF (buen primer paso para aprender). ¿Conviene terminar primero las vistas restantes (Pilotos, Equipos, Calendario, Race Viewer histórico) con MVVM + interfaces + tests, o empezar ya a separar un backend ASP.NET Core?
- **¿Cómo implementar el mapa y reproducción de carreras pasadas?** OpenF1 ofrece endpoints de ubicación/telemetría (`/v1/location`, `/v1/car_data`, `/v1/sessions`), además de `circuit_image` / `circuit_info_url` en `/v1/meetings`. Falta definir cómo normalizar coordenadas `(x, y)` y reproducirlas en WPF (ej. `Canvas` + timer/frame playback).
- **¿Qué motor de base de datos usar con EF Core?** (SQLite para iniciar localmente, PostgreSQL o SQL Server para escalar/cloud).
- **¿Qué versión de .NET usar para el backend y proyectos compartidos?** (LTS vs `net11.0`).
- **¿Cómo evolucionar hacia carreras en vivo?** (polling con `BackgroundService` + SignalR/WebSockets + Redis a futuro).

---

## 7. Cómo usar este archivo con otra IA (Prompt sugerido)

Puedes pasarle este `.md` a otra IA junto con un mensaje como:

> "Este es el archivo de contexto actual de mi proyecto de Fórmula 1 (`F1_RaceTrack`) para aprender C# y .NET. Ya integré OpenF1 en WPF y la página `Home` está prácticamente terminada. Con base en dónde estoy hoy, mi meta inmediata (completar las vistas y reproducir carreras pasadas con los puntos de los pilotos en el mapa), mi meta futura (carreras en vivo) y las tecnologías que quiero aprender (EF Core, xUnit, Clean Architecture, SOLID, Azure App Service, Kubernetes, Background Services, CI/CD y Redis):
> 1. Dime cuál debería ser el **siguiente paso concreto** y por qué (sin abarcar todo a la vez).
> 2. Propón un **roadmap por fases** realista que integre esos aprendizajes en el orden más lógico partiendo de lo que ya construí.
> 3. Enumera **exactamente qué conceptos debo aprender/repasar** para completar ese siguiente paso."
