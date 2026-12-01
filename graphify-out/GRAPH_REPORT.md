# Graph Report - GestorSolicitudes  (2026-12-01)

## Corpus Check
- 127 files · ~74,513 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 7 file(s) not represented in the graph (top: (none) 4, .props 1, .pubxml 1)

## Summary
- 1961 nodes · 5848 edges · 88 communities (61 shown, 27 thin omitted)
- Extraction: 71% EXTRACTED · 29% INFERRED · 0% AMBIGUOUS · INFERRED: 1693 edges (avg confidence: 0.86)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `b7030043`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- Main table and filters
- TestDb.NuevaCarpeta
- MainViewModel
- system_io
- SolicitudBuilder
- DocumentoDemasiadoGrandeException
- Solicitud
- SolicitudTests
- List
- RegistroErrores.RegistrarEn
- DocumentoHelper
- 3. Commits y prompts
- SolicitudEdicionViewModel
- CultureInfo
- MainViewModel.MainViewModel
- GranularidadEmbudo
- ColumnasTests
- GestorSolicitudes.Helpers
- DialogoService
- Application core and startup
- Idioma
- EstadoSolicitud
- GestorSolicitudes.Tests
- Editor buffer fields
- Localizacion.Texto
- WPF control tests
- Main window shell
- Attachment viewer window
- Legacy attachment migration
- FuentesTests
- EnumHelperTests
- SonarCloud CI workflow
- TestDb.NuevaRuta
- IReadOnlyList
- Offer editor fields
- InstanciaUnica
- Plan de reorganización en carpetas
- Event editor commands
- Traducciones
- DatosOferta
- Evento
- Desktop build workflow
- Dates and interest fields
- DialogosNulos
- Reorganización del proyecto en carpetas
- 5.1 Producción
- DocumentosSolicitud
- PreferenciaCsvTests
- TextoYCsvTests
- Attachment viewer layout
- ArquitecturaTests
- Attachment row control
- Application
- Solution and dependencies
- EstadisticasSolicitud.Calcular
- Decisión: estados, transiciones y reapertura
- Attachment row XAML
- Filter panel toggles
- EstadisticasConsultaTests.Recargar_LeeLaTablaUnaVezAunqueCambienLosFiltros
- ViewModelPaginacionTests.ConVeinticincoSolicitudes
- Application lifecycle
- GestorSolicitudes.Tests
- ResultadoGuardar
- FuentesTests
- Requirements window
- Metric header cards
- PestanasTests
- CsvExportador.Construir
- CulturaApp
- Fact
- Plan de reorganización en carpetas
- Funnel chart command
- EnumHelper.Descripcion
- Project file packages
- Attachment state enum
- OpenCode configuration
- StyleCop configuration
- Language flag icons
- Search text box
- Column header styling
- Filter selectors panel
- Days column
- Caveman persona

## God Nodes (most connected - your core abstractions)
1. `SolicitudBuilder` - 301 edges
2. `MainViewModel` - 264 edges
3. `SolicitudEdicionViewModel` - 150 edges
4. `SolicitudTests` - 112 edges
5. `Window` - 110 edges
6. `Solicitud` - 109 edges
7. `DialogoFalso` - 101 edges
8. `SolicitudEdicionTests` - 91 edges
9. `Evento` - 63 edges
10. `EstadoSolicitud` - 62 edges

## Surprising Connections (you probably didn't know these)
- `10. Resultado esperado` --references--> `FuentesTests`  [INFERRED]
  02-DOCS/decisiones/reorganizacion-en-carpetas.md → GestorSolicitudes.Tests/Views/FuentesTests.cs
- `9. Riesgos` --references--> `FuentesTests`  [INFERRED]
  02-DOCS/decisiones/reorganizacion-en-carpetas.md → GestorSolicitudes.Tests/Views/FuentesTests.cs
- `1. Decisiones tomadas` --references--> `FuentesTests`  [INFERRED]
  02-DOCS/plan-refactor-carpetas.md → GestorSolicitudes.Tests/Views/FuentesTests.cs
- `2. Reglas de cada commit` --references--> `FuentesTests`  [INFERRED]
  02-DOCS/plan-refactor-carpetas.md → GestorSolicitudes.Tests/Views/FuentesTests.cs
- `5. Riesgos` --references--> `FuentesTests`  [INFERRED]
  02-DOCS/plan-refactor-carpetas.md → GestorSolicitudes.Tests/Views/FuentesTests.cs

## Import Cycles
- None detected.

## Communities (88 total, 27 thin omitted)

### Community 0 - "Main table and filters"
Cohesion: 0.03
Nodes (78): ActualHeight, AlturaEntrevistas, AlturaEnviadas, AlturaOfertas, AlturaRespondidas, BuscarFechasCommand, CancelarCommand, ColumnasVm.Columnas (+70 more)

### Community 1 - "TestDb.NuevaCarpeta"
Cohesion: 0.16
Nodes (5): MigradorAdjuntosTests, TemporalesAdjuntosTests, TestDb, TemporalesAdjuntos, Carpeta

### Community 2 - "MainViewModel"
Cohesion: 0.06
Nodes (7): ViewModelTests, MainViewModel, ColumnasVm, GranularidadEmbudoItem, NivelesInteres, TamanosPagina, TieneEdicion

### Community 6 - "Solicitud"
Cohesion: 0.04
Nodes (39): Solicitud, ContactoEmail, ContactoNombre, ContactoTelefono, DiasDesdeSolicitud, DiasHastaRespuesta, DiasProceso, Empresa (+31 more)

### Community 9 - "RegistroErrores.RegistrarEn"
Cohesion: 0.25
Nodes (3): RegistroErroresTests, RegistroErrores, Ruta

### Community 11 - "3. Commits y prompts"
Cohesion: 0.29
Nodes (7): 3. Commits y prompts, Etapa H0. Preparación, Etapa H1. Regla de arquitectura, Etapa H2. Mover los ficheros, Etapa H3. Que la capa no quede vacía, Etapa H4. Tests, Etapa H5. Cierre

### Community 12 - "SolicitudEdicionViewModel"
Cohesion: 0.06
Nodes (10): SolicitudEdicionTests, FechasDelSeguimiento, SolicitudEdicionViewModel, AdmiteMotivo, EstadosDisponibles, EventosEdicion, EventosEliminados, HayCambios (+2 more)

### Community 13 - "CultureInfo"
Cohesion: 0.14
Nodes (7): EnumDescripcionConverter, EstadoAColorConverter, FechaCortaConverter, InteresATextoEstrellasConverter, NuloAVisibilidadConverter, VerGraficaATextoConverter, ConvertidorTests

### Community 14 - "MainViewModel.MainViewModel"
Cohesion: 0.06
Nodes (19): DialogoFalso, AbrirEnlaceLanza, AdjuntosAbiertos, Avisos, Confirmaciones, DestinoElegido, DestinosCsvPedidos, EnlacesAbiertos (+11 more)

### Community 15 - "GranularidadEmbudo"
Cohesion: 0.14
Nodes (12): EmbudoHelperTests, EmbudoHelper, EmbudoPeriodo, AlturaEntrevistas, AlturaEnviadas, AlturaOfertas, AlturaRespondidas, Maximo (+4 more)

### Community 16 - "ColumnasTests"
Cohesion: 0.12
Nodes (11): 5.4 Tests, ColumnasTests, ColumnasHelper, Ruta, ColumnaItem, Clave, Columna, Nombre (+3 more)

### Community 18 - "DialogoService"
Cohesion: 0.13
Nodes (3): 7. Orden de migración, ManejadorErroresTests, DialogoService

### Community 20 - "Idioma"
Cohesion: 0.12
Nodes (9): LocalizacionTests, Idioma, Aleman, Castellano, Ingles, IdiomaItem, Localizacion, CulturaActual (+1 more)

### Community 21 - "EstadoSolicitud"
Cohesion: 0.06
Nodes (27): EstadoSolicitud, EnRevision, EntrevistaFinal, EntrevistaRrhh, EntrevistaTecnica, Enviada, OfertaAceptada, OfertaRechazada (+19 more)

### Community 23 - "Editor buffer fields"
Cohesion: 0.08
Nodes (25): NuloAVisibilidad, Editor.AdmiteMotivo, Editor.ContactoEmail, Editor.ContactoNombre, Editor.ContactoTelefono, Editor.Estado, Editor.EstadosDisponibles, Editor.FechaCierre (+17 more)

### Community 24 - "Localizacion.Texto"
Cohesion: 0.19
Nodes (5): RangoPagina, TituloGrafica, AdjuntoCarta, AdjuntoCv, ReaperturaResumen

### Community 25 - "WPF control tests"
Cohesion: 0.11
Nodes (5): Adjunto, CabeceraMetricas, PestanaAdjuntos, PestanaOferta, PestanaSeguimiento

### Community 26 - "Main window shell"
Cohesion: 0.10
Nodes (3): IconoBandeja, MainWindow, TaskbarIcon

### Community 28 - "Legacy attachment migration"
Cohesion: 0.19
Nodes (4): MigradorAdjuntos, FilaPendiente, LecturaAdjunto, Resuelto

### Community 31 - "EnumHelperTests"
Cohesion: 0.29
Nodes (3): EnumHelperTests, SinDescripcion, Uno

### Community 32 - "SonarCloud CI workflow"
Cohesion: 0.10
Nodes (20): runs-on, steps, SONAR_TOKEN, jobs, build, name, on, pull_request (+12 more)

### Community 33 - "TestDb.NuevaRuta"
Cohesion: 0.21
Nodes (5): AppDbContextConFallo, FalloSaveChangesUnaVez, Fallar, ContextoQueFallaUnaVez, Fallar

### Community 34 - "IReadOnlyList"
Cohesion: 0.16
Nodes (7): PaginadorTests, Paginador, ResultadoPagina, PuedeAvanzar, PuedeIrAInicio, PuedeIrAlFinal, PuedeRetroceder

### Community 35 - "Offer editor fields"
Cohesion: 0.12
Nodes (16): AbrirEnlaceCommand, Editor.EnlaceOferta, Editor.Interes, Editor.Modalidad, Editor.Origen, Editor.Portal, Editor.PretensionSalarial, Editor.Requisitos (+8 more)

### Community 37 - "InstanciaUnica"
Cohesion: 0.26
Nodes (3): InstanciaUnicaTests, InstanciaUnica, EsPrimera

### Community 38 - "Plan de reorganización en carpetas"
Cohesion: 0.25
Nodes (8): 3. Commits y prompts, Etapa C0. Preparación, Etapa C1. Preparar los tests, Etapa C2. Models y Data, Etapa C3. Helpers, Etapa C4. Converters, ViewModels y Views, Etapa C5. Tests por capa, Etapa C6. Cierre

### Community 39 - "Event editor commands"
Cohesion: 0.12
Nodes (15): AbrirAdjuntoCommand, AdjuntarCartaCommand, AdjuntarCvCommand, AnadirEventoCommand, DataContext.EliminarEventoCommand, DataContext.TiposEvento, Descripcion, Editor.AdjuntoCarta (+7 more)

### Community 40 - "Traducciones"
Cohesion: 0.12
Nodes (9): Criterio, Cómo se vigila, Fuera de alcance, La capa Infrastructure, Por qué una capa plana, Regla de dependencias, ColoresEstado, Traducciones (+1 more)

### Community 41 - "DatosOferta"
Cohesion: 0.06
Nodes (27): DatosOferta, Modalidad, Hibrido, Presencial, Remoto, SinIndicar, Origen, AplicacionDirecta (+19 more)

### Community 42 - "Evento"
Cohesion: 0.06
Nodes (15): AppDbContext, Eventos, RutaBaseDatos, Solicitudes, AppDbContextTests, EventoViewModelTests, Evento, Descripcion (+7 more)

### Community 43 - "Desktop build workflow"
Cohesion: 0.12
Nodes (15): runs-on, steps, jobs, build, name, on, pull_request, push (+7 more)

### Community 44 - "Dates and interest fields"
Cohesion: 0.16
Nodes (15): FechaCorta, InteresATextoEstrellas, FechaEntrevista, FechaPrimeraRespuesta, FechaSolicitud, Interes, Portal, ProximoSeguimiento (+7 more)

### Community 45 - "DialogosNulos"
Cohesion: 0.15
Nodes (3): DialogosNulosTests, DialogosNulos, IDialogoService

### Community 46 - "Reorganización del proyecto en carpetas"
Cohesion: 0.18
Nodes (10): 10. Resultado esperado, 11. Fuera de alcance, 1. Objetivo, 2. Criterio, 3. Árbol propuesto, 4. Qué se queda en la raíz y por qué, 6. IDE0130, 8. Comprobaciones (+2 more)

### Community 47 - "5.1 Producción"
Cohesion: 0.19
Nodes (11): Qué se mueve, 5.1 Producción, 1. Decisiones tomadas, ViewModelTestExtensions, CsvExportador, Enlaces, EstadisticasSolicitud, TextoHelper (+3 more)

### Community 48 - "DocumentosSolicitud"
Cohesion: 0.08
Nodes (9): EsquemaDb, DocumentosSolicitudTests, NormalizarMotivosTests, VerificarColumnasTests, DocumentosSolicitud, Carta, Cv, SolicitudId (+1 more)

### Community 49 - "PreferenciaCsvTests"
Cohesion: 0.13
Nodes (10): PreferenciaCsvTests, PreferenciaCsv, Ruta, Coma, PuntoYComa, Tabulador, Window, VentanaSeparadorCsv (+2 more)

### Community 51 - "Attachment viewer layout"
Cohesion: 0.14
Nodes (15): AnteriorBoton, BarraPaginas, CajaTexto, ImagenPagina, ScrollContenido, SiguienteBoton, TextoAviso, TextoPagina (+7 more)

### Community 52 - "ArquitecturaTests"
Cohesion: 0.15
Nodes (6): 2. Reglas de cada commit, 4. Pruebas manuales, 5. Riesgos, 6. Fuera de este plan, Plan de reorganización de Helpers, ArquitecturaTests

### Community 53 - "Attachment row control"
Cohesion: 0.25
Nodes (6): FilaAdjunto, Adjunto, ComandoAbrir, ComandoAdjuntar, ComandoQuitar, Etiqueta

### Community 54 - "Application"
Cohesion: 0.50
Nodes (4): Application, borde, marco, Border

### Community 55 - "Solution and dependencies"
Cohesion: 0.18
Nodes (10): GestorSolicitudes.Tests, net8.0-windows10.0.19041, StyleCop.Analyzers (1.2.0-beta.556), Microsoft.NET.Sdk, coverlet.msbuild (10.0.1), Microsoft.NET.Test.Sdk (17.11.1), TngTech.ArchUnitNET (0.13.4), xunit (2.9.2) (+2 more)

### Community 58 - "Decisión: estados, transiciones y reapertura"
Cohesion: 0.07
Nodes (29): Decisión: documentos en la base de datos, Tabla DocumentosSolicitud (BLOB sin navegación), Límite de 2 MB como invariante del almacén, Migración idempotente de adjuntos antiguos a la base, Temporales para abrir documentos, Decisión: edición con búfer y modelo encapsulado, HayCambios y ResolverCambiosPendientes, SolicitudEdicionViewModel (búfer de edición) (+21 more)

### Community 61 - "Attachment row XAML"
Cohesion: 0.20
Nodes (9): Adjunto.Nombre, Adjunto.Tipo, ComandoAbrir, ComandoAdjuntar, ComandoQuitar, raiz, UserControl, Etiqueta (+1 more)

### Community 62 - "Filter panel toggles"
Cohesion: 0.29
Nodes (7): PanelDesdeAbierto, PanelEstadosAbierto, PanelHastaAbierto, BotonDesde, BotonEstados, BotonHasta, ToggleButton

### Community 63 - "EstadisticasConsultaTests.Recargar_LeeLaTablaUnaVezAunqueCambienLosFiltros"
Cohesion: 0.11
Nodes (5): EstadisticasConsultaTests, ContadorDeConsultas, LecturasDeLaTabla, ContextoContador, LecturasDeLaTabla

### Community 71 - "ResultadoGuardar"
Cohesion: 0.33
Nodes (4): ResultadoGuardar, Cancelar, Descartar, Guardar

### Community 72 - "FuentesTests"
Cohesion: 0.17
Nodes (4): 5.2 `FuentesTests` es el único acoplamiento real, 5.3 csproj y XAML, 5.5 Documentación, 5. Movimientos y decisiones que se mantienen

### Community 73 - "Requirements window"
Cohesion: 0.28
Nodes (4): TextoRequisitos, Window, VentanaRequisitos, TextBox

### Community 75 - "Metric header cards"
Cohesion: 0.25
Nodes (7): EnEntrevista, MediaDiasRespuesta, OfertasRecibidas, ProcesosAbiertos, TasaRespuesta, TotalSolicitudes, UserControl

### Community 78 - "CulturaApp"
Cohesion: 0.18
Nodes (4): CulturaApp, PreferenciaIdiomaTests, PreferenciaIdioma, Ruta

### Community 80 - "Plan de reorganización en carpetas"
Cohesion: 0.25
Nodes (7): 1. Decisiones tomadas, 2. Reglas de cada commit, 4. Pruebas manuales, 5. Riesgos, 6. Fuera de este plan, Plan de reorganización en carpetas, ManejadorErrores

### Community 82 - "Funnel chart command"
Cohesion: 0.40
Nodes (5): ConfigurarGraficaCommand, VerGraficaATexto, VerGrafica, BotonGrafica, Button

### Community 85 - "Project file packages"
Cohesion: 0.29
Nodes (7): net8.0-windows10.0.19041, GestorSolicitudes, StyleCop.Analyzers (1.2.0-beta.556), Microsoft.NET.Sdk, CommunityToolkit.Mvvm (8.3.2), Hardcodet.NotifyIcon.Wpf (2.0.1), Microsoft.EntityFrameworkCore.Sqlite (8.0.31)

### Community 87 - "Attachment state enum"
Cohesion: 0.29
Nodes (7): EstadoAdjunto, Ausente, DemasiadoGrande, Fuera, Ilegible, Leido, SinRuta

### Community 90 - "OpenCode configuration"
Cohesion: 0.33
Nodes (5): instructions, plugin, $schema, skills, paths

### Community 92 - "StyleCop configuration"
Cohesion: 0.40
Nodes (4): companyName, $schema, settings, documentationRules

### Community 93 - "Language flag icons"
Cohesion: 0.40
Nodes (5): BanderaAlemania, BanderaEspana, BanderaInglaterra, Grid_Cabecera, Grid

### Community 95 - "Search text box"
Cohesion: 0.67
Nodes (3): TextoBusqueda, BuscarEmpresas, TextBox

### Community 99 - "Column header styling"
Cohesion: 0.67
Nodes (3): Decisión: fondo de las cabeceras de columnas, Estilo CabeceraColumna (DataGridColumnHeader), Test AppXaml_LosEstilosConPlantillaSeComponenAlPintar

### Community 102 - "Filter selectors panel"
Cohesion: 0.67
Nodes (3): StackPanel_Selectores, StackPanelOpciones, StackPanel

## Knowledge Gaps
- **362 isolated node(s):** `Avisos`, `Informes`, `Errores`, `Confirmaciones`, `PreguntasGuardar` (+357 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 539 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **27 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `MainViewModel` connect `MainViewModel` to `DocumentoDemasiadoGrandeException`, `SolicitudTests`, `List`, `MainViewModel.MainViewModel`, `GranularidadEmbudo`, `ColumnasTests`, `GestorSolicitudes.Helpers`, `DialogoService`, `Idioma`, `EstadoSolicitud`, `Localizacion.Texto`, `WPF control tests`, `RelayCommand`, `TestDb.NuevaRuta`, `InstanciaUnica`, `Evento`, `DialogosNulos`, `5.1 Producción`, `DocumentosSolicitud`, `EstadisticasConsultaTests.Recargar_LeeLaTablaUnaVezAunqueCambienLosFiltros`, `ViewModelPaginacionTests.ConVeinticincoSolicitudes`, `MainViewModel.TryGuardar`, `Application lifecycle`, `Fact`, `EnumHelper.Descripcion`?**
  _High betweenness centrality (0.156) - this node is a cross-community bridge._
- **Are the 267 inferred relationships involving `SolicitudBuilder` (e.g. with `5.4 Tests` and `MigradorAdjuntosTests.Migrar_BaseSinColumnasDeRuta_NoHaceNada()`) actually correct?**
  _`SolicitudBuilder` has 267 INFERRED edges - model-reasoned connections that need verification._
- **What connects `Avisos`, `Informes`, `Errores` to the rest of the system?**
  _362 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Main table and filters` be split into smaller, more focused modules?**
  _Cohesion score 0.02531645569620253 - nodes in this community are weakly interconnected._
- **Why does `SolicitudBuilder` connect `SolicitudBuilder` to `TestDb.NuevaCarpeta`, `MainViewModel`, `TestDb.NuevaRuta`, `ViewModelPaginacionTests.ConVeinticincoSolicitudes`, `Solicitud`, `SolicitudTests`, `DatosOferta`, `Evento`, `SolicitudEdicionViewModel`, `CsvExportador.Construir`, `MainViewModel.MainViewModel`, `Fact`, `ColumnasTests`, `DocumentosSolicitud`, `GestorSolicitudes.Tests`, `EstadisticasSolicitud.Calcular`, `WPF control tests`, `EstadisticasConsultaTests.Recargar_LeeLaTablaUnaVezAunqueCambienLosFiltros`?**
  _High betweenness centrality (0.154) - this node is a cross-community bridge._
- **Are the 157 inferred relationships involving `MainViewModel` (e.g. with `5.1 Producción` and `App.OnStartup()`) actually correct?**
  _`MainViewModel` has 157 INFERRED edges - model-reasoned connections that need verification._
- **Should `MainViewModel` be split into smaller, more focused modules?**
  _Cohesion score 0.06263173742848539 - nodes in this community are weakly interconnected._