# Reorganización del proyecto en carpetas

> Decisión de diseño aceptada. El orden de ejecución, los commits y los prompts están en
> `plan-refactor-carpetas.md`, retirado al completarse y conservado en el historial de git. Las
> carpetas de test llevan nombres en inglés, como las capas de producción.
>
> Nota posterior: la mudanza de la infraestructura a `Infrastructure/` está en
> `plan-refactor-helpers.md`, también retirado y en git, y en `capa-infrastructure.md`. El árbol
> de §3 y las tablas de §5.1 describen el estado anterior a ese cambio; `Helpers/` se queda con
> nueve utilidades puras.

## 1. Objetivo

Sacar de la raíz los `.cs` que pertenecen a una capa y agruparlos por la función que cumplen,
sin cambiar el comportamiento ni los namespaces de producción. La raíz queda reservada para el
arranque, el Núcleo, los metadatos del proyecto y los ficheros que WPF/MSBuild esperan ahí.

La reorganización no introduce carpetas por funcionalidad dentro de una capa (por ejemplo
`Helpers/Documentos` o `Views/Pestanas`). La frontera que ya vigila ArchUnitNET es la capa, y
subdividirla obligaría a cambiar las reglas y los namespaces sin añadir una frontera nueva.

## 2. Criterio

- **Una carpeta por capa**, no por tipo de fichero: `Models/`, `Data/`, `Helpers/`,
  `Converters/`, `ViewModels/`, `Views/`.
- **El namespace no cambia**: ya coincide con la carpeta (`GestorSolicitudes.Models` →
  `Models/`). Así no hay que tocar `using` y ArchUnitNET sigue clasificando cada tipo igual.
- **La raíz es el Núcleo** (`namespace GestorSolicitudes`) más `App` y los metadatos del
  proyecto. No se crea una carpeta `Nucleo/`: la regla de arquitectura detecta el Núcleo como
  `GestorSolicitudes.<tipo>` y moverlo obligaría a cambiar `ArquitecturaTests` y los `using` de
  `Localizacion` repartidos por media aplicación.
- **`Views/` se queda plano**. Los XAML se declaran a mano en el `.csproj` y `FuentesTests` los
  busca en `Views/`; dividirlos en subcarpetas obliga a tocar el csproj, los `x:Class`, los
  `xmlns` y los tests sin crear una frontera nueva.
- **No hay subcarpetas dentro de las capas**. ArchUnitNET solo reconoce un nivel
  (`GestorSolicitudes.Helpers.<tipo>`). Una subcarpeta con namespace propio quedaría fuera de
  la regla; con el namespace plano, IDE0130 avisaría.
- **Los tests se agrupan por capa**, pero conservan el namespace `GestorSolicitudes.Tests`
  (ver §5.4).

## 3. Árbol propuesto

```text
GestorSolicitudes/
├─ .editorconfig
├─ .gitattributes
├─ .gitignore
├─ .graphifyignore
├─ AGENTS.md
├─ CONTEXT.md
├─ Directory.Build.props
├─ GestorSolicitudes.csproj
├─ GestorSolicitudes.slnx
├─ global.json
├─ LICENSE.txt
├─ opencode.json
├─ README.md
├─ stylecop.json
│
├─ App.xaml
├─ App.xaml.cs
├─ CulturaApp.cs
├─ InternalsVisibleTo.cs
├─ Localizacion.cs
├─ ManejadorErrores.cs
├─ MigradorAdjuntos.cs
│
├─ Models/
│  ├─ DatosOferta.cs
│  ├─ DocumentosSolicitud.cs
│  ├─ EmbudoPeriodo.cs
│  ├─ Enumeraciones.cs
│  ├─ EstadoSolicitudExtensiones.cs
│  ├─ Evento.cs
│  └─ Solicitud.cs
│
├─ Data/
│  ├─ AppDbContext.cs
│  └─ EsquemaDb.cs
│
├─ Helpers/
│  ├─ AdjuntosHelper.cs
│  ├─ ColumnasHelper.cs
│  ├─ CsvExportador.cs
│  ├─ DocumentoDemasiadoGrandeException.cs
│  ├─ DocumentoHelper.cs
│  ├─ EmbudoHelper.cs
│  ├─ Enlaces.cs
│  ├─ EnumHelper.cs
│  ├─ EstadisticasSolicitud.cs
│  ├─ InstanciaUnica.cs
│  ├─ LectorAdjuntos.cs
│  ├─ Paginador.cs
│  ├─ PreferenciaCsv.cs
│  ├─ PreferenciaIdioma.cs
│  ├─ RegistroErrores.cs
│  ├─ TemporalesAdjuntos.cs
│  ├─ TextoHelper.cs
│  └─ Traducciones.cs
│
├─ Converters/
│  ├─ ColoresEstado.cs
│  └─ Convertidores.cs
│
├─ ViewModels/
│  ├─ Adjunto.cs
│  ├─ ColumnaItem.cs
│  ├─ ColumnasViewModel.cs
│  ├─ EventoViewModel.cs
│  ├─ IDialogoService.cs
│  ├─ MainViewModel.cs
│  └─ SolicitudEdicionViewModel.cs
│
├─ Views/
│  ├─ CabeceraMetricas.xaml
│  ├─ CabeceraMetricas.xaml.cs
│  ├─ DialogoService.cs
│  ├─ FilaAdjunto.xaml
│  ├─ FilaAdjunto.xaml.cs
│  ├─ MainWindow.xaml
│  ├─ MainWindow.xaml.cs
│  ├─ PestanaAdjuntos.xaml
│  ├─ PestanaAdjuntos.xaml.cs
│  ├─ PestanaOferta.xaml
│  ├─ PestanaOferta.xaml.cs
│  ├─ PestanaSeguimiento.xaml
│  ├─ PestanaSeguimiento.xaml.cs
│  ├─ VentanaRequisitos.xaml
│  ├─ VentanaRequisitos.xaml.cs
│  ├─ VentanaSeparadorCsv.xaml
│  ├─ VentanaSeparadorCsv.xaml.cs
│  ├─ VisorAdjuntoWindow.xaml
│  └─ VisorAdjuntoWindow.xaml.cs
│
├─ Resources/
│  └─ appicon.ico
│
├─ GestorSolicitudes.Tests/
│  ├─ GestorSolicitudes.Tests.csproj
│  ├─ Models/
│  │  ├─ SolicitudBuilder.cs
│  │  ├─ SolicitudBuilderTests.cs
│  │  └─ SolicitudTests.cs
│  ├─ Data/
│  │  ├─ AppDbContextTests.cs
│  │  ├─ DocumentosSolicitudTests.cs
│  │  ├─ NormalizarMotivosTests.cs
│  │  └─ VerificarColumnasTests.cs
│  ├─ Helpers/
│  │  ├─ CsvExportadorTests.cs
│  │  ├─ DocumentoHelperTests.cs
│  │  ├─ EmbudoHelperTests.cs
│  │  ├─ EnlacesTests.cs
│  │  ├─ EnumHelperTests.cs
│  │  ├─ EstadisticasSolicitudTests.cs
│  │  ├─ InstanciaUnicaTests.cs
│  │  ├─ LectorAdjuntosTests.cs
│  │  ├─ PaginadorTests.cs
│  │  ├─ PreferenciaCsvTests.cs
│  │  ├─ PreferenciaIdiomaTests.cs
│  │  ├─ RegistroErroresTests.cs
│  │  ├─ TemporalesAdjuntosTests.cs
│  │  └─ TextoYCsvTests.cs
│  ├─ ViewModels/
│  │  ├─ ColumnasTests.cs
│  │  ├─ EstadisticasConsultaTests.cs
│  │  ├─ EventoViewModelTests.cs
│  │  ├─ SolicitudEdicionTests.cs
│  │  ├─ ViewModelAdjuntosTests.cs
│  │  ├─ ViewModelCsvTests.cs
│  │  ├─ ViewModelDialogosTests.cs
│  │  ├─ ViewModelEmbudoTests.cs
│  │  ├─ ViewModelPaginacionTests.cs
│  │  └─ ViewModelTests.cs
│  ├─ Views/
│  │  ├─ ConvertidorTests.cs
│  │  ├─ FuentesTests.cs
│  │  └─ PestanasTests.cs
│  ├─ Core/
│  │  ├─ LocalizacionTests.cs
│  │  ├─ ManejadorErroresTests.cs
│  │  └─ MigradorAdjuntosTests.cs
│  └─ Infrastructure/
│     ├─ ArquitecturaTests.cs
│     ├─ DialogoFalso.cs
│     ├─ TestDb.cs
│     └─ ViewModelTestExtensions.cs
│
├─ 02-DOCS/
│  └─ ...
├─ .github/
│  └─ ...
├─ .opencode/
│  └─ ...
├─ bin/              (generado)
├─ obj/              (generado)
├─ .vs/              (local)
└─ graphify-out/     (no versionado)
```

## 4. Qué se queda en la raíz y por qué

| Fichero / carpeta | Motivo |
| --- | --- |
| `App.xaml`, `App.xaml.cs` | Es el `ApplicationDefinition` declarado en el csproj: arranque, recursos globales, cultura y preferencias. |
| `Localizacion.cs`, `CulturaApp.cs` | Núcleo (`namespace GestorSolicitudes`). `Localizacion` es la fachada de idioma que usan todas las capas. |
| `ManejadorErrores.cs`, `MigradorAdjuntos.cs` | Núcleo: combinan base de datos con diálogos o registro. No pueden ir a `Helpers` sin romper la regla de capas. |
| `InternalsVisibleTo.cs` | Metadato del ensamblado, no código de una capa. |
| `.slnx`, `.csproj`, `Directory.Build.props`, `global.json`, `stylecop.json`, `.editorconfig`, `.gitignore`, `.gitattributes`, `.graphifyignore`, `opencode.json` | Configuración del repositorio y del build. |
| `README.md`, `AGENTS.md`, `CONTEXT.md`, `LICENSE.txt` | Documentación y licencia. |
| `Resources/` | Icono de la ventana, del ejecutable y de la bandeja. |
| `.github/`, `.opencode/`, `02-DOCS/` | CI, instrucciones para agentes y documentación de diseño. |

## 5. Movimientos y decisiones que se mantienen

### 5.1 Producción

| Destino | Ficheros | Nota |
| --- | --- | --- |
| `Models/` | `DatosOferta`, `DocumentosSolicitud`, `EmbudoPeriodo`, `Enumeraciones`, `EstadoSolicitudExtensiones`, `Evento`, `Solicitud` | Entidades, enums y registros del dominio. |
| `Data/` | `AppDbContext`, `EsquemaDb` | SQLite y esquema. |
| `Helpers/` | `AdjuntosHelper`, `ColumnasHelper`, `CsvExportador`, `DocumentoDemasiadoGrandeException`, `DocumentoHelper`, `EmbudoHelper`, `Enlaces`, `EnumHelper`, `EstadisticasSolicitud`, `InstanciaUnica`, `LectorAdjuntos`, `Paginador`, `PreferenciaCsv`, `PreferenciaIdioma`, `RegistroErrores`, `TemporalesAdjuntos`, `TextoHelper`, `Traducciones` | Utilidades puras o de infraestructura sin diálogos ni Vistas. |
| `Converters/` | `ColoresEstado`, `Convertidores` | Conversores WPF. |
| `ViewModels/` | `Adjunto`, `ColumnaItem`, `ColumnasViewModel`, `EventoViewModel`, `IDialogoService`, `MainViewModel`, `SolicitudEdicionViewModel` | Estado de la UI y contrato de diálogos. |
| `Views/` | Los XAML y sus code-behind, más `DialogoService` | La implementación WPF de `IDialogoService`. |

Decisiones que no cambian con la mudanza:

- `Adjunto` se queda en `ViewModels`: es una proyección para la fila de la vista, no una
  entidad de base de datos.
- `IDialogoService` se queda en `ViewModels`; `DialogoService` en `Views`; `DialogosNulos` es
  solo de los tests.
- `Traducciones` se queda en `Helpers` para que los helpers puedan traducir; `Localizacion` y
  `CulturaApp` siguen en el Núcleo.
- `EsquemaDb` va a `Data`; `InstanciaUnica` y `RegistroErrores` a `Helpers`.
- `EmbudoPeriodo` y `EstadisticasSolicitud` siguen en `Models` y `Helpers` respectivamente,
  como están hoy.

### 5.2 `FuentesTests` es el único acoplamiento real

`GestorSolicitudes.Tests/Views/FuentesTests.cs` lee los ficheros por ruta y asumía que los `.cs`
de producción estaban en la raíz. **Hubo que hacerlo independiente de la estructura antes de
mover nada** (es el requisito que ya apunta `CONTEXT.md`):

- `FicherosDeCodigo()`: enumerar la raíz y cada carpeta de capa con `TopDirectoryOnly`
  (`Models`, `Data`, `Helpers`, `Converters`, `ViewModels`, `Views`). No usar
  `SearchOption.AllDirectories` sobre la raíz: metería `bin/`, `obj/` y el proyecto de tests.
- `FicherosDelModeloDeVista()`: leer solo `ViewModels/`.
- `FicherosDeTest()`: si los tests se agrupan en subcarpetas, enumerar de forma recursiva el
  proyecto de tests excluyendo `bin/` y `obj/`, o enumerar explícitamente sus carpetas.
- Las rutas fijas a `Views/` y `App.xaml` no cambian, porque `Views/` y `App.xaml` se quedan
  donde están.
- `TodosLosXamlDeViewsSeDeclaranComoPaginaEnElCsproj` sigue igual.

### 5.3 csproj y XAML

No hay cambios en `GestorSolicitudes.csproj` si `App.xaml` sigue en la raíz y `Views/` sigue
plano. Si en el futuro se mueve algún XAML, hay que actualizar su `<Page Include="...">` y el
`<ApplicationDefinition>`; el XAML no se compila a BAML si la ruta no coincide y la aplicación
falla al buscar el recurso.

### 5.4 Tests

- Carpetas por capa, pero **namespace `GestorSolicitudes.Tests` sin cambios**. Así `TestDb`,
  `DialogoFalso`, `SolicitudBuilder` y `ViewModelTestExtensions` se siguen viendo sin añadir
  `using` en cada test.
- `ArquitecturaTests` y los helpers de test van a `Infrastructure/`; los tests de `Localizacion`,
  `ManejadorErrores` y `MigradorAdjuntos`, que son del Núcleo, a `Core/`.
- `ColumnasTests` mezcla `ColumnasHelper` y `ColumnasViewModel`; se deja en `ViewModels/`
  porque prueba la preferencia que usa la interfaz, no una utilidad aislada.
- Si se activa IDE0130 (ver §6), hay dos opciones: desactivarlo solo para
  `GestorSolicitudes.Tests/**` o renombrar los namespaces de test a
  `GestorSolicitudes.Tests.<Carpeta>` y añadir los `using` correspondientes. La primera es la
  recomendada: los tests no son capas de la aplicación.

### 5.5 Documentación

Al terminar hay que actualizar:

- `README.md`, sección «Estructura»: decía que los `.cs` vivían en la raíz.
- `AGENTS.md`, primer párrafo de «Arquitectura»: la misma frase.
- `CONTEXT.md`: quitar la reorganización de «Fuera del plan» y anotar la decisión.
- Este documento, si la propuesta cambia durante la revisión.

## 6. IDE0130

Se activa al final, cuando las carpetas y los namespaces ya coincidan:

```ini
dotnet_diagnostic.IDE0130.severity = warning
```

No activarlo antes: con `EnforceCodeStyleInBuild=true` y `TreatWarningsAsErrors=true`, un
namespace que no coincida con su carpeta se convierte en error de compilación. En producción
no debería avisar ninguno porque los namespaces ya son los de las carpetas; en tests, aplicar
la excepción de §5.4 o renombrarlos.

## 7. Orden de migración

Cada paso es un commit reversible, con `git mv` para conservar el historial. La lista completa,
con sus prompts, está en `plan-refactor-carpetas.md`, ya retirado: el historial de git la conserva.
En resumen: primero se hace `FuentesTests`
independiente de la estructura, después se mueven `Models` y `Data`, `Helpers`, `Converters` y
`ViewModels`, y `DialogoService` a `Views`; luego se agrupan los tests por capa; y al final se
actualiza la documentación y se activa IDE0130.

Después de mover, `graphify update .` para refrescar el grafo; `graphify-out/` no se versiona.

## 8. Comprobaciones

- `dotnet test` en verde (incluye `ArquitecturaTests` y `FuentesTests`).
- `dotnet format GestorSolicitudes.slnx --verify-no-changes`.
- `dotnet run` en Windows: abrir la ventana, cambiar de pestaña, abrir un adjunto, exportar
  CSV y cambiar de idioma.
- Revisar que en la raíz solo quedan los ficheros de §4.
- Comprobar que no hay XAML sin `<Page>` ni `x:Class` desactualizado.
- Pasar `sonarcloud-gate` antes del push, como en cualquier cambio de código.

## 9. Riesgos

- **`FuentesTests`**: es el único test que depende de rutas físicas. Si se mueve antes de
  adaptarlo, falla por motivos que no tienen que ver con el código.
- **IDE0130 + warnings as errors**: activarlo antes de tiempo rompe el build.
- **XAML**: moverlo obliga a tocar csproj, `x:Class` y `xmlns`; por eso la propuesta lo deja
  en `Views/`.
- **Historial de git**: usar `git mv` y commits pequeños para que el diff sea un rename.
- **Tests**: cambiarles el namespace añade `using` en casi todos los ficheros; por eso se
  mantiene `GestorSolicitudes.Tests` y se agrupan solo por carpeta.

## 10. Resultado esperado

La raíz deja de tener 40 y pico `.cs` sueltos y pasa a mostrar las capas de un vistazo:

```text
Models/  Data/  Helpers/  Converters/  ViewModels/  Views/
```

El código no cambia de comportamiento, los namespaces de producción no cambian y las reglas de
arquitectura siguen siendo las mismas. La única deuda que se paga es adaptar `FuentesTests`
antes de mover y decidir qué hacer con IDE0130 en el proyecto de tests.

## 11. Fuera de alcance

- **Reorganizar `Helpers/`.** Hecho: los nueve ficheros de infraestructura están en
  `Infrastructure/` (ver `capa-infrastructure.md`).
- Subdividir `Views/` en `Windows/` y `Controls/`.
