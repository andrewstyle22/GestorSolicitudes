# Graph Report - GestorSolicitudes  (2026-11-30)

## Corpus Check
- 125 files · ~71,395 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 6 file(s) not represented in the graph (top: (none) 4, .props 1, .ico 1)

## Summary
- 1911 nodes · 5885 edges · 101 communities (63 shown, 38 thin omitted)
- Extraction: 71% EXTRACTED · 29% INFERRED · 0% AMBIGUOUS · INFERRED: 1717 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `16835ee4`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- Main table and filters
- TestDb.NuevaCarpeta
- Fact
- DialogoFalso
- SolicitudBuilder
- MainViewModel
- Solicitud
- EstadoSolicitud
- SolicitudEdicionViewModel
- DocumentoDemasiadoGrandeException
- SolicitudTests
- SolicitudBuilder.Construir
- SolicitudEdicionTests
- CultureInfo
- MainViewModel.MainViewModel
- GranularidadEmbudo
- ColumnaItem
- GestorSolicitudes.Helpers
- IDialogoService
- Application core and startup
- Idioma
- MotivoRechazo
- GestorSolicitudes.Tests
- Editor buffer fields
- Localizacion.Texto
- WPF control tests
- Main window shell
- Attachment viewer window
- Legacy attachment migration
- List
- PreferenciaCsvTests
- SonarCloud CI workflow
- TestDb.NuevaRuta
- IReadOnlyList
- Offer editor fields
- GestorSolicitudes.ViewModels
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
- EsquemaDb.VerificarColumnasFaltantes
- CSV separator dialog
- TextoYCsvTests
- Attachment viewer layout
- ArquitecturaTests
- Attachment row control
- PreferenciaIdiomaTests
- Solution and dependencies
- Origen
- EstadisticasSolicitud.Calcular
- Decisión: estados, transiciones y reapertura
- ColumnasTests
- Attachment row XAML
- Filter panel toggles
- EF Core interceptors
- TipoEvento
- ViewModelPaginacionTests.ConVeinticincoSolicitudes
- Application lifecycle
- ResultadoGuardar
- FuentesTests
- Requirements window
- Modalidad
- Metric header cards
- PestanasTests
- CsvExportador.Construir
- Localizacion
- ViewModelCsvTests.EscribirCsv_EnRutaValidaGuardaElContenido
- 5.4 Tests
- Funnel chart command
- EnumHelper.Descripcion
- Project file packages
- Attachment state enum
- Convertidores.cs
- OpenCode configuration
- Action
- StyleCop configuration
- Language flag icons
- NotaReapertura
- Search text box
- Column header styling
- Filter selectors panel
- Days column
- Caveman persona

## God Nodes (most connected - your core abstractions)
1. `SolicitudBuilder` - 301 edges
2. `MainViewModel` - 262 edges
3. `SolicitudEdicionViewModel` - 156 edges
4. `Solicitud` - 126 edges
5. `SolicitudTests` - 112 edges
6. `Window` - 110 edges
7. `DialogoFalso` - 109 edges
8. `SolicitudEdicionTests` - 91 edges
9. `EstadoSolicitud` - 63 edges
10. `Evento` - 63 edges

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

## Communities (101 total, 38 thin omitted)

### Community 0 - "Main table and filters"
Cohesion: 0.03
Nodes (78): ActualHeight, AlturaEntrevistas, AlturaEnviadas, AlturaOfertas, AlturaRespondidas, BuscarFechasCommand, CancelarCommand, ColumnasVm.Columnas (+70 more)

### Community 1 - "TestDb.NuevaCarpeta"
Cohesion: 0.07
Nodes (18): AppDbContext, Eventos, RutaBaseDatos, MigradorAdjuntosTests, AppDbContextTests, DocumentosSolicitudTests, NormalizarMotivosTests, TemporalesAdjuntosTests (+10 more)

### Community 3 - "DialogoFalso"
Cohesion: 0.07
Nodes (18): DialogoFalso, AbrirEnlaceLanza, AdjuntosAbiertos, Avisos, Confirmaciones, DestinoElegido, DestinosCsvPedidos, EnlacesAbiertos (+10 more)

### Community 5 - "MainViewModel"
Cohesion: 0.09
Nodes (6): MainViewModel, ColumnasVm, GranularidadEmbudoItem, NivelesInteres, TamanosPagina, TieneEdicion

### Community 6 - "Solicitud"
Cohesion: 0.05
Nodes (40): Solicitudes, Solicitud, ContactoEmail, ContactoNombre, ContactoTelefono, DiasDesdeSolicitud, DiasHastaRespuesta, DiasProceso (+32 more)

### Community 7 - "EstadoSolicitud"
Cohesion: 0.07
Nodes (16): EnlacesTests, EstadoSolicitud, EnRevision, EntrevistaFinal, EntrevistaRrhh, EntrevistaTecnica, Enviada, OfertaAceptada (+8 more)

### Community 8 - "SolicitudEdicionViewModel"
Cohesion: 0.09
Nodes (8): SolicitudEdicionViewModel, AdmiteMotivo, EstadosDisponibles, EventosEdicion, EventosEliminados, HayCambios, MotivosDelEstado, SeguimientoParaReapertura

### Community 9 - "DocumentoDemasiadoGrandeException"
Cohesion: 0.09
Nodes (8): ManejadorErroresTests, DocumentoHelperTests, LectorAdjuntosTests, RegistroErroresTests, DocumentoDemasiadoGrandeException, DocumentoHelper, RegistroErrores, Ruta

### Community 13 - "CultureInfo"
Cohesion: 0.14
Nodes (7): EnumDescripcionConverter, EstadoAColorConverter, FechaCortaConverter, InteresATextoEstrellasConverter, NuloAVisibilidadConverter, VerGraficaATextoConverter, ConvertidorTests

### Community 15 - "GranularidadEmbudo"
Cohesion: 0.12
Nodes (12): EmbudoHelperTests, EmbudoHelper, EmbudoPeriodo, AlturaEntrevistas, AlturaEnviadas, AlturaOfertas, AlturaRespondidas, Maximo (+4 more)

### Community 16 - "ColumnaItem"
Cohesion: 0.18
Nodes (7): ColumnaItem, Clave, Columna, Nombre, Visible, ColumnasViewModel, Columnas

### Community 18 - "IDialogoService"
Cohesion: 0.13
Nodes (3): 7. Orden de migración, IDialogoService, DialogoService

### Community 20 - "Idioma"
Cohesion: 0.22
Nodes (5): LocalizacionTests, Idioma, Aleman, Castellano, Ingles

### Community 21 - "MotivoRechazo"
Cohesion: 0.11
Nodes (12): MotivoRechazo, AceptoOtraOferta, CulturalFit, ExperienciaInsuficiente, ModalidadOUbicacion, NoIndicado, Otro, PuestoCanceladoOPausado (+4 more)

### Community 22 - "GestorSolicitudes.Tests"
Cohesion: 0.14
Nodes (3): GestorSolicitudes.Models, GestorSolicitudes.Tests, GestorSolicitudes.Data

### Community 23 - "Editor buffer fields"
Cohesion: 0.09
Nodes (22): NuloAVisibilidad, Editor.AdmiteMotivo, Editor.ContactoEmail, Editor.ContactoNombre, Editor.ContactoTelefono, Editor.Estado, Editor.EstadosDisponibles, Editor.FechaCierre (+14 more)

### Community 24 - "Localizacion.Texto"
Cohesion: 0.16
Nodes (5): RangoPagina, TituloGrafica, AdjuntoCarta, AdjuntoCv, ReaperturaResumen

### Community 25 - "WPF control tests"
Cohesion: 0.14
Nodes (5): Adjunto, CabeceraMetricas, PestanaAdjuntos, PestanaOferta, PestanaSeguimiento

### Community 26 - "Main window shell"
Cohesion: 0.10
Nodes (3): IconoBandeja, MainWindow, TaskbarIcon

### Community 28 - "Legacy attachment migration"
Cohesion: 0.19
Nodes (4): MigradorAdjuntos, FilaPendiente, LecturaAdjunto, Resuelto

### Community 31 - "PreferenciaCsvTests"
Cohesion: 0.25
Nodes (3): PreferenciaCsvTests, PreferenciaCsv, Ruta

### Community 32 - "SonarCloud CI workflow"
Cohesion: 0.10
Nodes (20): runs-on, steps, SONAR_TOKEN, jobs, build, name, on, pull_request (+12 more)

### Community 33 - "TestDb.NuevaRuta"
Cohesion: 0.25
Nodes (5): AppDbContextConFallo, FalloSaveChangesUnaVez, Fallar, ContextoQueFallaUnaVez, Fallar

### Community 34 - "IReadOnlyList"
Cohesion: 0.14
Nodes (7): PaginadorTests, Paginador, ResultadoPagina, PuedeAvanzar, PuedeIrAInicio, PuedeIrAlFinal, PuedeRetroceder

### Community 35 - "Offer editor fields"
Cohesion: 0.12
Nodes (16): AbrirEnlaceCommand, Editor.EnlaceOferta, Editor.Interes, Editor.Modalidad, Editor.Origen, Editor.Portal, Editor.PretensionSalarial, Editor.Requisitos (+8 more)

### Community 37 - "InstanciaUnica"
Cohesion: 0.26
Nodes (3): InstanciaUnicaTests, InstanciaUnica, EsPrimera

### Community 38 - "Plan de reorganización en carpetas"
Cohesion: 0.13
Nodes (14): 1. Decisiones tomadas, 2. Reglas de cada commit, 3. Commits y prompts, 4. Pruebas manuales, 5. Riesgos, 6. Fuera de este plan, Etapa C0. Preparación, Etapa C1. Preparar los tests (+6 more)

### Community 39 - "Event editor commands"
Cohesion: 0.12
Nodes (15): AbrirAdjuntoCommand, AdjuntarCartaCommand, AdjuntarCvCommand, AnadirEventoCommand, DataContext.EliminarEventoCommand, DataContext.TiposEvento, Descripcion, Editor.AdjuntoCarta (+7 more)

### Community 40 - "Traducciones"
Cohesion: 0.15
Nodes (3): ColoresEstado, Traducciones, IdiomaActual

### Community 42 - "Evento"
Cohesion: 0.10
Nodes (10): EventoViewModelTests, Evento, Descripcion, Fecha, Id, Solicitud, SolicitudId, Tipo (+2 more)

### Community 43 - "Desktop build workflow"
Cohesion: 0.12
Nodes (15): runs-on, steps, jobs, build, name, on, pull_request, push (+7 more)

### Community 44 - "Dates and interest fields"
Cohesion: 0.16
Nodes (15): FechaCorta, InteresATextoEstrellas, FechaEntrevista, FechaPrimeraRespuesta, FechaSolicitud, Interes, Portal, ProximoSeguimiento (+7 more)

### Community 46 - "Reorganización del proyecto en carpetas"
Cohesion: 0.15
Nodes (12): 10. Resultado esperado, 1. Objetivo, 2. Criterio, 3. Árbol propuesto, 4. Qué se queda en la raíz y por qué, 5.3 csproj y XAML, 5.5 Documentación, 5. Movimientos y decisiones que se mantienen (+4 more)

### Community 47 - "5.1 Producción"
Cohesion: 0.15
Nodes (6): 11. Fuera de alcance, 5.1 Producción, AdjuntosHelper, Carpeta, Enlaces, LectorAdjuntos

### Community 49 - "CSV separator dialog"
Cohesion: 0.25
Nodes (7): Coma, PuntoYComa, Tabulador, Window, VentanaSeparadorCsv, SeparadorElegido, RadioButton

### Community 51 - "Attachment viewer layout"
Cohesion: 0.14
Nodes (15): AnteriorBoton, BarraPaginas, CajaTexto, ImagenPagina, ScrollContenido, SiguienteBoton, TextoAviso, TextoPagina (+7 more)

### Community 53 - "Attachment row control"
Cohesion: 0.25
Nodes (6): FilaAdjunto, Adjunto, ComandoAbrir, ComandoAdjuntar, ComandoQuitar, Etiqueta

### Community 54 - "PreferenciaIdiomaTests"
Cohesion: 0.29
Nodes (3): PreferenciaIdiomaTests, PreferenciaIdioma, Ruta

### Community 55 - "Solution and dependencies"
Cohesion: 0.17
Nodes (10): GestorSolicitudes.Tests, net8.0-windows10.0.19041, StyleCop.Analyzers (1.2.0-beta.556), Microsoft.NET.Sdk, coverlet.msbuild (10.0.1), Microsoft.NET.Test.Sdk (17.11.1), TngTech.ArchUnitNET (0.13.4), xunit (2.9.2) (+2 more)

### Community 56 - "Origen"
Cohesion: 0.17
Nodes (10): Origen, AplicacionDirecta, FeriaDeEmpleo, Networking, Otro, RecruiterMeContacto, Referido, TipoAdjunto (+2 more)

### Community 57 - "EstadisticasSolicitud.Calcular"
Cohesion: 0.29
Nodes (3): EstadisticasSolicitudTests, EstadisticasSolicitud, ResumenEstadisticas

### Community 58 - "Decisión: estados, transiciones y reapertura"
Cohesion: 0.07
Nodes (29): Decisión: documentos en la base de datos, Tabla DocumentosSolicitud (BLOB sin navegación), Límite de 2 MB como invariante del almacén, Migración idempotente de adjuntos antiguos a la base, Temporales para abrir documentos, Decisión: edición con búfer y modelo encapsulado, HayCambios y ResolverCambiosPendientes, SolicitudEdicionViewModel (búfer de edición) (+21 more)

### Community 61 - "Attachment row XAML"
Cohesion: 0.20
Nodes (9): Adjunto.Nombre, Adjunto.Tipo, ComandoAbrir, ComandoAdjuntar, ComandoQuitar, raiz, UserControl, Etiqueta (+1 more)

### Community 62 - "Filter panel toggles"
Cohesion: 0.29
Nodes (7): PanelDesdeAbierto, PanelEstadosAbierto, PanelHastaAbierto, BotonDesde, BotonEstados, BotonHasta, ToggleButton

### Community 64 - "TipoEvento"
Cohesion: 0.18
Nodes (11): TipoEvento, Entrevista, Llamada, Nota, Oferta, PruebaTecnica, Reapertura, Rechazo (+3 more)

### Community 69 - "Application lifecycle"
Cohesion: 0.23
Nodes (5): Application, borde, marco, App, Border

### Community 71 - "ResultadoGuardar"
Cohesion: 0.32
Nodes (4): ResultadoGuardar, Cancelar, Descartar, Guardar

### Community 73 - "Requirements window"
Cohesion: 0.28
Nodes (4): TextoRequisitos, Window, VentanaRequisitos, TextBox

### Community 74 - "Modalidad"
Cohesion: 0.25
Nodes (5): Modalidad, Hibrido, Presencial, Remoto, SinIndicar

### Community 75 - "Metric header cards"
Cohesion: 0.25
Nodes (7): EnEntrevista, MediaDiasRespuesta, OfertasRecibidas, ProcesosAbiertos, TasaRespuesta, TotalSolicitudes, UserControl

### Community 78 - "Localizacion"
Cohesion: 0.16
Nodes (5): CulturaApp, IdiomaItem, Localizacion, CulturaActual, IdiomaActual

### Community 80 - "5.4 Tests"
Cohesion: 0.33
Nodes (5): 5.4 Tests, ViewModelTestExtensions, ColumnasHelper, Ruta, ManejadorErrores

### Community 82 - "Funnel chart command"
Cohesion: 0.40
Nodes (5): ConfigurarGraficaCommand, VerGraficaATexto, VerGrafica, BotonGrafica, Button

### Community 83 - "EnumHelper.Descripcion"
Cohesion: 0.15
Nodes (5): EnumHelperTests, SinDescripcion, Uno, EnumHelper, EnumItem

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

### Community 94 - "NotaReapertura"
Cohesion: 0.67
Nodes (3): Editor.NotaReapertura, NotaReapertura, TextBox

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
- **362 isolated node(s):** `RutaBaseDatos`, `Uno`, `Avisos`, `Informes`, `Errores` (+357 more)
  These have ≤1 connection - possible missing edges or undocumented components. (Counts symbols only; 503 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **38 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `MainViewModel` connect `MainViewModel` to `TestDb.NuevaCarpeta`, `Fact`, `DialogoFalso`, `Solicitud`, `SolicitudEdicionViewModel`, `DocumentoDemasiadoGrandeException`, `MainViewModel.MainViewModel`, `GranularidadEmbudo`, `ColumnaItem`, `IDialogoService`, `Idioma`, `MotivoRechazo`, `Localizacion.Texto`, `WPF control tests`, `List`, `RelayCommand`, `TestDb.NuevaRuta`, `IReadOnlyList`, `GestorSolicitudes.ViewModels`, `InstanciaUnica`, `Traducciones`, `Evento`, `5.1 Producción`, `TextoYCsvTests`, `DateTime`, `ColumnasTests`, `ViewModelPaginacionTests.ConVeinticincoSolicitudes`, `MainViewModel.Abrir`, `MainViewModel.Eliminar`, `Modalidad`, `ViewModelCsvTests.EscribirCsv_EnRutaValidaGuardaElContenido`, `5.4 Tests`, `EnumHelper.Descripcion`, `Action`?**
  _High betweenness centrality (0.157) - this node is a cross-community bridge._
- **Are the 267 inferred relationships involving `SolicitudBuilder` (e.g. with `5.4 Tests` and `MigradorAdjuntosTests.Migrar_BaseSinColumnasDeRuta_NoHaceNada()`) actually correct?**
  _`SolicitudBuilder` has 267 INFERRED edges - model-reasoned connections that need verification._
- **What connects `RutaBaseDatos`, `Uno`, `Avisos` to the rest of the system?**
  _362 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Main table and filters` be split into smaller, more focused modules?**
  _Cohesion score 0.02531645569620253 - nodes in this community are weakly interconnected._
- **Why does `Window` connect `Main table and filters` to `Filter selectors panel`, `Days column`, `Dates and interest fields`, `Funnel chart command`, `Main window shell`, `Language flag icons`, `Filter panel toggles`, `Search text box`?**
  _High betweenness centrality (0.121) - this node is a cross-community bridge._
- **Are the 156 inferred relationships involving `MainViewModel` (e.g. with `5.1 Producción` and `ColumnasTests.Columnas_CadaClaveTieneSuTextoEnElDiccionario()`) actually correct?**
  _`MainViewModel` has 156 INFERRED edges - model-reasoned connections that need verification._
- **Should `TestDb.NuevaCarpeta` be split into smaller, more focused modules?**
  _Cohesion score 0.06715506715506715 - nodes in this community are weakly interconnected._