# Graph Report - GestorSolicitudes  (2026-12-02)

## Corpus Check
- 132 files · ~77,997 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 7 file(s) not represented in the graph (top: (none) 4, .props 1, .pubxml 1)

## Summary
- 2014 nodes · 6131 edges · 103 communities (65 shown, 38 thin omitted)
- Extraction: 70% EXTRACTED · 30% INFERRED · 0% AMBIGUOUS · INFERRED: 1837 edges (avg confidence: 0.86)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `bfc55239`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- Main table and filters
- TestDb.NuevaCarpeta
- MainViewModel
- system_io
- Solicitud
- SolicitudBuilder
- List
- ViewModelAdjuntosTests
- DocumentoHelper
- 3. Commits y prompts
- SolicitudEdicionViewModel
- CultureInfo
- MainViewModel.MainViewModel
- EmbudoPeriodo
- ColumnasTests
- GestorSolicitudes.Tests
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
- Reloj
- FuentesTests
- MainViewModel
- AppDbContext
- SonarCloud CI workflow
- TestDb.NuevaRuta
- Paginador.Paginar
- Offer editor fields
- GestorSolicitudes.ViewModels
- App.OnStartup
- Plan de reorganización en carpetas
- Event editor commands
- Traducciones
- TipoEvento
- EventoViewModel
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
- Plan de refactor del reloj y las fechas
- Solution and dependencies
- Evento
- Fact
- Decisión: estados, transiciones y reapertura
- Attachment row XAML
- Filter panel toggles
- EstadisticasConsultaTests.Recargar_LeeLaTablaUnaVezAunqueCambienLosFiltros
- MotivoRechazo
- VentanaSeparadorCsv
- ViewModelPaginacionTests.ConVeinticincoSolicitudes
- DateTime
- ContadorDeConsultas.ReaderExecuting
- EstadisticasSolicitud.Calcular
- Modalidad
- Requirements window
- Enumeraciones.cs
- Metric header cards
- PestanasTests
- CsvExportador.Construir
- CulturaApp
- ViewModelCsvTests.EscribirCsv_EnRutaValidaGuardaElContenido
- RoutedEventArgs
- Enlaces.EsWeb
- Funnel chart command
- EnumHelper.Descripcion
- Project file packages
- ResultadoPagina
- Origen
- NormalizarMotivosTests.CrearBaseConFila
- OpenCode configuration
- StyleCop configuration
- Language flag icons
- ColoresEstado
- Search text box
- NotaReapertura
- Column header styling
- Filter selectors panel
- Days column
- Caveman persona

## God Nodes (most connected - your core abstractions)
1. `SolicitudBuilder` - 304 edges
2. `MainViewModel` - 269 edges
3. `SolicitudEdicionViewModel` - 161 edges
4. `Solicitud` - 132 edges
5. `SolicitudTests` - 113 edges
6. `Window` - 110 edges
7. `DialogoFalso` - 106 edges
8. `SolicitudEdicionTests` - 92 edges
9. `ViewModelDialogosTests` - 61 edges
10. `ViewModelTests` - 53 edges

## Surprising Connections (you probably didn't know these)
- `10. Resultado esperado` --references--> `FuentesTests`  [INFERRED]
  02-DOCS/decisiones/reorganizacion-en-carpetas.md → GestorSolicitudes.Tests/Views/FuentesTests.cs
- `9. Riesgos` --references--> `FuentesTests`  [INFERRED]
  02-DOCS/decisiones/reorganizacion-en-carpetas.md → GestorSolicitudes.Tests/Views/FuentesTests.cs
- `1. Decisiones tomadas` --references--> `FuentesTests`  [INFERRED]
  02-DOCS/plan-refactor-carpetas.md → GestorSolicitudes.Tests/Views/FuentesTests.cs
- `Etapa C5. Tests por capa` --references--> `FuentesTests`  [INFERRED]
  02-DOCS/plan-refactor-carpetas.md → GestorSolicitudes.Tests/Views/FuentesTests.cs
- `4. Qué se queda en la raíz y por qué` --references--> `Localizacion`  [INFERRED]
  02-DOCS/decisiones/reorganizacion-en-carpetas.md → Localizacion.cs

## Import Cycles
- None detected.

## Communities (103 total, 38 thin omitted)

### Community 0 - "Main table and filters"
Cohesion: 0.03
Nodes (78): ActualHeight, AlturaEntrevistas, AlturaEnviadas, AlturaOfertas, AlturaRespondidas, BuscarFechasCommand, CancelarCommand, ColumnasVm.Columnas (+70 more)

### Community 1 - "TestDb.NuevaCarpeta"
Cohesion: 0.06
Nodes (19): ManejadorErroresTests, MigradorAdjuntosTests, RegistroErroresTests, TemporalesAdjuntosTests, TestDb, TemporalesAdjuntos, Carpeta, ManejadorErrores (+11 more)

### Community 6 - "Solicitud"
Cohesion: 0.04
Nodes (39): Solicitud, ContactoEmail, ContactoNombre, ContactoTelefono, DiasDesdeSolicitud, DiasHastaRespuesta, DiasProceso, Empresa (+31 more)

### Community 10 - "DocumentoHelper"
Cohesion: 0.19
Nodes (4): DocumentoHelperTests, LectorAdjuntosTests, DocumentoDemasiadoGrandeException, DocumentoHelper

### Community 11 - "3. Commits y prompts"
Cohesion: 0.17
Nodes (11): 2. Reglas de cada commit, 3. Commits y prompts, 4. Pruebas manuales, 5. Riesgos, Etapa H0. Preparación, Etapa H1. Regla de arquitectura, Etapa H2. Mover los ficheros, Etapa H3. Que la capa no quede vacía (+3 more)

### Community 12 - "SolicitudEdicionViewModel"
Cohesion: 0.06
Nodes (11): SolicitudEdicionTests, FechasDelSeguimiento, SolicitudEdicionViewModel, AdmiteMotivo, EstadosDisponibles, EventosEdicion, EventosEliminados, HayCambios (+3 more)

### Community 13 - "CultureInfo"
Cohesion: 0.14
Nodes (7): EnumDescripcionConverter, EstadoAColorConverter, FechaCortaConverter, InteresATextoEstrellasConverter, NuloAVisibilidadConverter, VerGraficaATextoConverter, ConvertidorTests

### Community 14 - "MainViewModel.MainViewModel"
Cohesion: 0.05
Nodes (18): DialogoFalso, AbrirEnlaceLanza, AdjuntosAbiertos, Avisos, Confirmaciones, DestinoElegido, DestinosCsvPedidos, EnlacesAbiertos (+10 more)

### Community 15 - "EmbudoPeriodo"
Cohesion: 0.33
Nodes (6): EmbudoPeriodo, AlturaEntrevistas, AlturaEnviadas, AlturaOfertas, AlturaRespondidas, Maximo

### Community 16 - "ColumnasTests"
Cohesion: 0.10
Nodes (12): 5.4 Tests, ViewModelTestExtensions, ColumnasTests, ColumnasHelper, Ruta, ColumnaItem, Clave, Columna (+4 more)

### Community 17 - "GestorSolicitudes.Tests"
Cohesion: 0.15
Nodes (4): GestorSolicitudes.Helpers, GestorSolicitudes.Models, GestorSolicitudes.Tests, GestorSolicitudes.Converters

### Community 20 - "Idioma"
Cohesion: 0.15
Nodes (9): LocalizacionTests, Idioma, Aleman, Castellano, Ingles, IdiomaItem, Localizacion, CulturaActual (+1 more)

### Community 21 - "EstadoSolicitud"
Cohesion: 0.12
Nodes (15): EstadoSolicitud, EnRevision, EntrevistaFinal, EntrevistaRrhh, EntrevistaTecnica, Enviada, OfertaAceptada, OfertaRechazada (+7 more)

### Community 23 - "Editor buffer fields"
Cohesion: 0.09
Nodes (22): NuloAVisibilidad, Editor.AdmiteMotivo, Editor.ContactoEmail, Editor.ContactoNombre, Editor.ContactoTelefono, Editor.Estado, Editor.EstadosDisponibles, Editor.FechaCierre (+14 more)

### Community 24 - "Localizacion.Texto"
Cohesion: 0.15
Nodes (5): RangoPagina, TituloGrafica, AdjuntoCarta, AdjuntoCv, ReaperturaResumen

### Community 25 - "WPF control tests"
Cohesion: 0.14
Nodes (5): Adjunto, CabeceraMetricas, PestanaAdjuntos, PestanaOferta, PestanaSeguimiento

### Community 26 - "Main window shell"
Cohesion: 0.10
Nodes (3): IconoBandeja, MainWindow, TaskbarIcon

### Community 28 - "Reloj"
Cohesion: 0.14
Nodes (10): Decisiones, El reloj y las fechas, Límites conocidos, RelojTests, RelojFijo, Hoy, LocalTimeZone, Reloj (+2 more)

### Community 30 - "MainViewModel"
Cohesion: 0.06
Nodes (7): ViewModelEmbudoTests, MainViewModel, ColumnasVm, GranularidadEmbudoItem, NivelesInteres, TamanosPagina, TieneEdicion

### Community 31 - "AppDbContext"
Cohesion: 0.22
Nodes (4): AppDbContext, RutaBaseDatos, Solicitudes, AppDbContextTests

### Community 32 - "SonarCloud CI workflow"
Cohesion: 0.10
Nodes (20): runs-on, steps, SONAR_TOKEN, jobs, build, name, on, pull_request (+12 more)

### Community 33 - "TestDb.NuevaRuta"
Cohesion: 0.23
Nodes (5): AppDbContextConFallo, FalloSaveChangesUnaVez, Fallar, ContextoQueFallaUnaVez, Fallar

### Community 35 - "Offer editor fields"
Cohesion: 0.12
Nodes (16): AbrirEnlaceCommand, Editor.EnlaceOferta, Editor.Interes, Editor.Modalidad, Editor.Origen, Editor.Portal, Editor.PretensionSalarial, Editor.Requisitos (+8 more)

### Community 37 - "App.OnStartup"
Cohesion: 0.07
Nodes (12): 2. Criterio, Application, borde, marco, App, EsquemaDb, VerificarColumnasTests, InstanciaUnicaTests (+4 more)

### Community 38 - "Plan de reorganización en carpetas"
Cohesion: 0.13
Nodes (14): 1. Decisiones tomadas, 2. Reglas de cada commit, 3. Commits y prompts, 4. Pruebas manuales, 5. Riesgos, 6. Fuera de este plan, Etapa C0. Preparación, Etapa C1. Preparar los tests (+6 more)

### Community 39 - "Event editor commands"
Cohesion: 0.12
Nodes (15): AbrirAdjuntoCommand, AdjuntarCartaCommand, AdjuntarCvCommand, AnadirEventoCommand, DataContext.EliminarEventoCommand, DataContext.TiposEvento, Descripcion, Editor.AdjuntoCarta (+7 more)

### Community 40 - "Traducciones"
Cohesion: 0.13
Nodes (9): Criterio, Cómo se vigila, Fuera de alcance, La capa Infrastructure, Por qué una capa plana, Regla de dependencias, 6. Fuera de este plan, Traducciones (+1 more)

### Community 41 - "TipoEvento"
Cohesion: 0.17
Nodes (11): TipoEvento, Entrevista, Llamada, Nota, Oferta, PruebaTecnica, Reapertura, Rechazo (+3 more)

### Community 42 - "EventoViewModel"
Cohesion: 0.18
Nodes (3): EventoViewModelTests, EventoViewModel, Original

### Community 43 - "Desktop build workflow"
Cohesion: 0.12
Nodes (15): runs-on, steps, jobs, build, name, on, pull_request, push (+7 more)

### Community 44 - "Dates and interest fields"
Cohesion: 0.16
Nodes (15): FechaCorta, InteresATextoEstrellas, FechaEntrevista, FechaPrimeraRespuesta, FechaSolicitud, Interes, Portal, ProximoSeguimiento (+7 more)

### Community 45 - "DialogosNulos"
Cohesion: 0.10
Nodes (7): DialogosNulosTests, DialogosNulos, IDialogoService, ResultadoGuardar, Cancelar, Descartar, Guardar

### Community 46 - "Reorganización del proyecto en carpetas"
Cohesion: 0.15
Nodes (12): 10. Resultado esperado, 11. Fuera de alcance, 1. Objetivo, 3. Árbol propuesto, 4. Qué se queda en la raíz y por qué, 5.3 csproj y XAML, 5.5 Documentación, 5. Movimientos y decisiones que se mantienen (+4 more)

### Community 47 - "5.1 Producción"
Cohesion: 0.20
Nodes (16): Qué se mueve, 5.1 Producción, 1. Decisiones tomadas, 5. Riesgos, CsvExportador, Enlaces, EstadisticasSolicitud, Paginador (+8 more)

### Community 48 - "DocumentosSolicitud"
Cohesion: 0.18
Nodes (5): DocumentosSolicitudTests, DocumentosSolicitud, Carta, Cv, SolicitudId

### Community 49 - "PreferenciaCsvTests"
Cohesion: 0.25
Nodes (3): PreferenciaCsvTests, PreferenciaCsv, Ruta

### Community 51 - "Attachment viewer layout"
Cohesion: 0.17
Nodes (12): BarraPaginas, CajaTexto, ImagenPagina, ScrollContenido, TextoAviso, TextoPagina, Window, StackPanel (+4 more)

### Community 53 - "Attachment row control"
Cohesion: 0.25
Nodes (6): FilaAdjunto, Adjunto, ComandoAbrir, ComandoAdjuntar, ComandoQuitar, Etiqueta

### Community 54 - "Plan de refactor del reloj y las fechas"
Cohesion: 0.15
Nodes (12): 2. Reglas de cada commit, 3. Commits y prompts, 4. Pruebas manuales, 6. Fuera de este plan, Etapa T0. Preparación, Etapa T1. El reloj, Etapa T2. La entidad, Etapa T3. Los helpers (+4 more)

### Community 55 - "Solution and dependencies"
Cohesion: 0.17
Nodes (10): GestorSolicitudes.Tests, net8.0-windows10.0.19041, StyleCop.Analyzers (1.2.0-beta.556), Microsoft.NET.Sdk, coverlet.msbuild (10.0.1), Microsoft.NET.Test.Sdk (17.11.1), TngTech.ArchUnitNET (0.13.4), xunit (2.9.2) (+2 more)

### Community 56 - "Evento"
Cohesion: 0.15
Nodes (9): Eventos, SolicitudBuilderTests, Evento, Descripcion, Fecha, Id, Solicitud, SolicitudId (+1 more)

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
Cohesion: 0.25
Nodes (3): EstadisticasConsultaTests, ContextoContador, LecturasDeLaTabla

### Community 64 - "MotivoRechazo"
Cohesion: 0.18
Nodes (11): MotivoRechazo, AceptoOtraOferta, CulturalFit, ExperienciaInsuficiente, ModalidadOUbicacion, NoIndicado, Otro, PuestoCanceladoOPausado (+3 more)

### Community 65 - "VentanaSeparadorCsv"
Cohesion: 0.25
Nodes (7): Coma, PuntoYComa, Tabulador, Window, VentanaSeparadorCsv, SeparadorElegido, RadioButton

### Community 69 - "EstadisticasSolicitud.Calcular"
Cohesion: 0.25
Nodes (3): 1. Decisiones tomadas, ResumenEstadisticas, SeguimientoPendiente

### Community 72 - "Modalidad"
Cohesion: 0.25
Nodes (6): DatosOferta, Modalidad, Hibrido, Presencial, Remoto, SinIndicar

### Community 73 - "Requirements window"
Cohesion: 0.28
Nodes (4): TextoRequisitos, Window, VentanaRequisitos, TextBox

### Community 74 - "Enumeraciones.cs"
Cohesion: 0.25
Nodes (7): GranularidadEmbudo, Dia, Mes, Semana, TipoAdjunto, Carta, Cv

### Community 75 - "Metric header cards"
Cohesion: 0.25
Nodes (7): EnEntrevista, MediaDiasRespuesta, OfertasRecibidas, ProcesosAbiertos, TasaRespuesta, TotalSolicitudes, UserControl

### Community 80 - "RoutedEventArgs"
Cohesion: 0.29
Nodes (3): AnteriorBoton, SiguienteBoton, Button

### Community 82 - "Funnel chart command"
Cohesion: 0.40
Nodes (5): ConfigurarGraficaCommand, VerGraficaATexto, VerGrafica, BotonGrafica, Button

### Community 83 - "EnumHelper.Descripcion"
Cohesion: 0.18
Nodes (5): EnumHelperTests, SinDescripcion, Uno, EnumHelper, EnumItem

### Community 85 - "Project file packages"
Cohesion: 0.29
Nodes (7): net8.0-windows10.0.19041, GestorSolicitudes, StyleCop.Analyzers (1.2.0-beta.556), Microsoft.NET.Sdk, CommunityToolkit.Mvvm (8.3.2), Hardcodet.NotifyIcon.Wpf (2.0.1), Microsoft.EntityFrameworkCore.Sqlite (8.0.31)

### Community 86 - "ResultadoPagina"
Cohesion: 0.29
Nodes (5): ResultadoPagina, PuedeAvanzar, PuedeIrAInicio, PuedeIrAlFinal, PuedeRetroceder

### Community 87 - "Origen"
Cohesion: 0.29
Nodes (7): Origen, AplicacionDirecta, FeriaDeEmpleo, Networking, Otro, RecruiterMeContacto, Referido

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

### Community 97 - "NotaReapertura"
Cohesion: 0.67
Nodes (3): Editor.NotaReapertura, NotaReapertura, TextBox

### Community 99 - "Column header styling"
Cohesion: 0.67
Nodes (3): Decisión: fondo de las cabeceras de columnas, Estilo CabeceraColumna (DataGridColumnHeader), Test AppXaml_LosEstilosConPlantillaSeComponenAlPintar

### Community 102 - "Filter selectors panel"
Cohesion: 0.67
Nodes (3): StackPanel_Selectores, StackPanelOpciones, StackPanel

## Knowledge Gaps
- **368 isolated node(s):** `Hoy`, `LocalTimeZone`, `FechasDelSeguimiento`, `Ruta`, `Proveedor` (+363 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 560 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **38 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `MainViewModel` connect `MainViewModel` to `MainViewModel`, `Theory`, `Solicitud`, `List`, `ViewModelAdjuntosTests`, `SolicitudEdicionViewModel`, `MainViewModel.MainViewModel`, `ColumnasTests`, `EstadoSolicitud`, `Localizacion.Texto`, `WPF control tests`, `Reloj`, `TestDb.NuevaRuta`, `GestorSolicitudes.ViewModels`, `App.OnStartup`, `EventoViewModel`, `DialogosNulos`, `5.1 Producción`, `DocumentosSolicitud`, `Solicitud.Reabrir`, `EstadisticasConsultaTests.Recargar_LeeLaTablaUnaVezAunqueCambienLosFiltros`, `ViewModelPaginacionTests.ConVeinticincoSolicitudes`, `DateTime`, `EstadisticasSolicitud.Calcular`, `ViewModelCsvTests.EscribirCsv_EnRutaValidaGuardaElContenido`, `MainViewModel.CargarTextosLocalizados`, `TextoHelper.NormalizarBusqueda`?**
  _High betweenness centrality (0.169) - this node is a cross-community bridge._
- **Are the 268 inferred relationships involving `SolicitudBuilder` (e.g. with `5.4 Tests` and `MigradorAdjuntosTests.Migrar_BaseSinColumnasDeRuta_NoHaceNada()`) actually correct?**
  _`SolicitudBuilder` has 268 INFERRED edges - model-reasoned connections that need verification._
- **What connects `Hoy`, `LocalTimeZone`, `FechasDelSeguimiento` to the rest of the system?**
  _368 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Main table and filters` be split into smaller, more focused modules?**
  _Cohesion score 0.02531645569620253 - nodes in this community are weakly interconnected._
- **Why does `SolicitudBuilder` connect `SolicitudBuilder` to `TestDb.NuevaCarpeta`, `MainViewModel`, `SolicitudBuilder.Asignar`, `Theory`, `Solicitud`, `ViewModelAdjuntosTests`, `SolicitudEdicionViewModel`, `MainViewModel.MainViewModel`, `ColumnasTests`, `GestorSolicitudes.Tests`, `WPF control tests`, `Reloj`, `MainViewModel`, `AppDbContext`, `TestDb.NuevaRuta`, `DocumentosSolicitud`, `Evento`, `Fact`, `SolicitudEdicionTests.AplicarAdjuntos_RecortaEspacios`, `EstadisticasConsultaTests.Recargar_LeeLaTablaUnaVezAunqueCambienLosFiltros`, `ViewModelPaginacionTests.ConVeinticincoSolicitudes`, `SolicitudEdicionTests.AplicarEconomico_VuelcaNulos`, `CsvExportador.Construir`, `ViewModelCsvTests.EscribirCsv_EnRutaValidaGuardaElContenido`, `MainViewModel.CargarTextosLocalizados`?**
  _High betweenness centrality (0.129) - this node is a cross-community bridge._
- **Are the 161 inferred relationships involving `MainViewModel` (e.g. with `Decisiones` and `5.1 Producción`) actually correct?**
  _`MainViewModel` has 161 INFERRED edges - model-reasoned connections that need verification._
- **Should `TestDb.NuevaCarpeta` be split into smaller, more focused modules?**
  _Cohesion score 0.06165099268547544 - nodes in this community are weakly interconnected._