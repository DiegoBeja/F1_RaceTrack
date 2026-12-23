# Contexto del Proyecto: F1_RaceTrack (`F1App`)

> **Propósito de este documento:** Dar contexto completo del estado actual, la visión y los objetivos de aprendizaje de este proyecto para poder compartirlo con otra IA (o retomarlo más adelante) y recibir recomendaciones claras sobre **cuál es el siguiente paso** y **qué conceptos estudiar/aprender ahora**.

---

## 1. Resumen y Visión del Proyecto

Este es un proyecto personal de **Fórmula 1** cuyo objetivo principal es **aprender C# y .NET** de forma práctica, evolucionando gradualmente desde una app sencilla hasta una arquitectura más completa orientada a producción.

### ¿Qué hará la aplicación?
- Consumir una **API de Fórmula 1** (aún por elegir e integrar) para mostrar información de:
  - **Pilotos** (`Pilots`)
  - **Equipos / Escuderías** (`Teams`)
  - **Calendario / Temporada** (`Schedule`)
  - **Visualizador de carrera** (`Race Viewer`), mostrando el mapa/trazado del circuito y los puntos representando la posición de los pilotos.
- **Alcance actual (primera meta funcional):** Implementar la visualización y reproducción de **carreras pasadas (históricas)**, con los puntos de los pilotos moviéndose en el mapa.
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

> **Nota importante para quien recomiende el siguiente paso:** El proyecto apenas va empezando. Se busca un **aprendizaje progresivo**, construyendo primero bases sólidas antes de introducir infraestructura compleja como Redis, Azure o Kubernetes.

---

## 3. Estado Actual del Proyecto (Hasta dónde va)

**Etapa actual:** Esqueleto inicial de la interfaz de escritorio en **WPF** (solo navegación básica entre páginas placeholder).

### Lo que SÍ existe hoy
- Repositorio Git inicializado en `main` con remoto en `https://github.com/DiegoBeja/F1_RaceTrack.git`.
- Un único proyecto WPF: `F1App/F1App.csproj`.
- Una ventana principal (`MainWindow`) con una barra de navegación superior oscura (`#1E1E1E`) y un `Frame` (`ContentView`) para cambiar de vista.
- **5 páginas placeholder** creadas (`Home`, `Pilots`, `Teams`, `Schedule`, `Race Viewer`), cada una con únicamente un `TextBlock` indicando su nombre.
- Navegación funcional mediante eventos `Click` en code-behind (`MainWindow.xaml.cs`), cargando `HomePage` por defecto al abrir la app.
- Archivo `F1App/.gitignore` creado (pero aún sin commitear en Git).
- Carpeta `F1App/Resources/` creada (vacía).

### Lo que NO existe todavía
- No hay archivo de solución (`.sln` / `.slnx`).
- No hay paquetes NuGet instalados.
- No hay modelos de dominio, DTOs, servicios, ni clientes HTTP para consumir una API de F1.
- No hay patrón **MVVM** (ni ViewModels, ni `ICommand`, ni `INotifyPropertyChanged`); todo está en code-behind.
- No hay capa de backend / Web API (ASP.NET Core).
- No hay Clean Architecture ni proyectos separados por capas.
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
└── F1App/
    ├── .gitignore                 (untracked en Git)
    ├── App.xaml
    ├── App.xaml.cs
    ├── AssemblyInfo.cs
    ├── F1App.csproj
    ├── MainWindow.xaml
    ├── MainWindow.xaml.cs
    ├── Resources/                 (carpeta vacía)
    └── Views/
        ├── HomePage.xaml
        ├── HomePage.xaml.cs
        ├── PilotsPage.xaml
        ├── PilotsPage.xaml.cs
        ├── RaceViewer.xaml
        ├── RaceViewer.xaml.cs
        ├── SchedulePage.xaml
        ├── SchedulePage.xaml.cs
        ├── TeamsPages.xaml        (la clase interna se llama TeamsPage)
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

### Detalle de archivos actuales
- **`App.xaml` / `App.xaml.cs`:** Arranca con `StartupUri="MainWindow.xaml"`. Incluye el namespace `xmlns:local="clr-namespace:F1App.Views"` (actualmente sin usar en `App.xaml`) y `Application.Resources` vacío.
- **`MainWindow.xaml` / `MainWindow.xaml.cs`:**
  - Ventana de `800x450` con título `"F1"`.
  - `Grid` de 2 filas: barra superior (`Border` fondo `#1E1E1E`) con un `StackPanel` horizontal centrado y 5 botones (`Home`, `Pilots`, `Teams`, `Schedule`, `Race Viewer`) + fila inferior con `<Frame x:Name="ContentView" NavigationUIVisibility="Hidden"/>`.
  - El constructor navega a `new HomePage()`. Cada evento `Click` crea y navega a una nueva instancia de la página correspondiente.
- **`Views/HomePage.xaml(.cs)`:** `TextBlock` con `"Home"`. El code-behind contiene un método `GoPilots_Click` que llama a `NavigationService.Navigate(new PilotsPage());`, actualmente **no enlazado** a ningún control en el XAML.
- **`Views/PilotsPage.xaml(.cs)`:** `TextBlock` con `"Pilots"`.
- **`Views/TeamsPages.xaml(.cs)`:** `TextBlock` con `"Teams"`. La clase es `F1App.Views.TeamsPage`.
- **`Views/SchedulePage.xaml(.cs)`:** `TextBlock` con `"Schedule"`.
- **`Views/RaceViewer.xaml(.cs)`:** `TextBlock` con `"Race"`.
- **`AssemblyInfo.cs`:** Configuración estándar de `ThemeInfo` generada por la plantilla WPF.
- **`F1App/.gitignore`:** Ignora `bin/`, `obj/`, `.vs/`, `*.user`, `*.suo`, `.vscode/`.

### Estado de Git
- **Rama actual:** `main` (sincronizada con `origin/main`).
- **Remoto:** `https://github.com/DiegoBeja/F1_RaceTrack.git`
- **Commits:** 1 commit (`0b3cf34 Initial commit`).
- **Pendiente / untracked:** `F1App/.gitignore`.

---

## 5. Observaciones Técnicas y Detalles Menores Detectados

Cosas pequeñas ya detectadas en el estado actual que conviene tener en cuenta antes de escalar el proyecto:

1. **Archivos compilados trackeados en Git:** En el commit inicial se subieron `F1App/bin/` y `F1App/obj/`. Además, el `.gitignore` está dentro de `F1App/` y aún no está commiteado. Conviene mover `.gitignore` a la raíz del repositorio (`F1-project/.gitignore`), commitearlo y sacar `bin/` y `obj/` del índice de Git (`git rm -r --cached F1App/bin F1App/obj`).
2. **Inconsistencia de nombre en `Teams`:** El archivo se llama `TeamsPages.xaml` / `TeamsPages.xaml.cs` (plural), pero la clase declarada es `TeamsPage` (singular).
3. **Código sin usar / plantilla:**
   - `HomePage.xaml.cs` tiene `GoPilots_Click` sin ningún botón conectado en `HomePage.xaml` (y `NavigationService` es nullable al tener `<Nullable>enable</Nullable>`).
   - Todos los `.xaml.cs` dentro de `Views/` conservan el comentario XML de plantilla `/// <summary> Interaction logic for MainWindow.xaml </summary>`.
   - `App.xaml` declara `xmlns:local="clr-namespace:F1App.Views"` sin utilizarlo.
4. **TargetFramework (`net11.0-windows`):** El cliente actual es WPF sobre Windows (`net11.0-windows`). Hay que considerar compatibilidad de paquetes NuGet, hosting en Azure App Service y contenedores Linux/Kubernetes cuando se cree el backend (normalmente un proyecto separado ASP.NET Core sobre una versión LTS de .NET si se busca máxima compatibilidad con cloud/contenedores, o validar soporte de .NET 11 en los proveedores).
5. **Sin archivo de solución:** Actualmente no hay un `.sln` / `.slnx` en la raíz, lo cual será necesario en cuanto se agreguen proyectos de Clean Architecture, API y pruebas con xUnit.
6. **Entorno de terminal:** En la sesión donde se inspeccionó el proyecto, `dotnet` no apareció en el `PATH` de la terminal (probablemente se desarrolla desde Visual Studio).

---

## 6. Decisiones Arquitectónicas Abiertas

Al planear los siguientes pasos, todavía falta decidir:

- **¿Qué API de F1 usar?** (por ejemplo, una API con datos históricos y de telemetría/ubicación para poder pintar los puntos de los pilotos en el mapa en carreras pasadas y luego evaluar soporte en vivo).
- **¿Cómo dividir cliente vs backend?** Actualmente existe un cliente de escritorio WPF, pero objetivos como **Azure App Service, Kubernetes, Redis, Background Services y EF Core** encajan naturalmente teniendo un **backend en ASP.NET Core** que consuma/procese/guarde la API de F1 y exponga endpoints (y a futuro SignalR/WebSockets para carreras en vivo) hacia el cliente WPF (u otro frontend).
- **¿Mantener WPF con MVVM o considerar también otro cliente a futuro?** (por ahora el punto de partida es WPF).
- **¿Qué motor de base de datos usar con EF Core?** (SQLite para iniciar localmente, PostgreSQL o SQL Server para escalar/cloud).
- **¿Qué versión de .NET usar para el backend y la solución?** (LTS vs `net11.0`).

---

## 7. Cómo usar este archivo con otra IA (Prompt sugerido)

Puedes pasarle este `.md` a otra IA junto con un mensaje como:

> "Este es el archivo de contexto actual de mi proyecto de Fórmula 1 para aprender C# y .NET. Con base en dónde estoy hoy, mi meta inmediata (mostrar información de pilotos/carreras y reproducir carreras pasadas con los puntos de los pilotos en el mapa), mi meta futura (carreras en vivo) y las tecnologías que quiero aprender (EF Core, xUnit, Clean Architecture, SOLID, Azure App Service, Kubernetes, Background Services, CI/CD y Redis):
> 1. Dime cuál debería ser el **siguiente paso concreto** y por qué (sin abarcar todo a la vez).
> 2. Propón un **roadmap por fases** realista que integre esos aprendizajes en el orden más lógico.
> 3. Enumera **exactamente qué conceptos debo aprender/repasar** para completar ese siguiente paso."
