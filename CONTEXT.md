# Estado del proyecto
Plan `02-DOCS/plan-refactor-mai.md` completado (punto de control final cerrado el 10-dic-2026): todos los puntos de control están verdes y el árbol de trabajo está limpio. Los planes completados (reorganización en carpetas y Helpers incluidos), las revisiones de clean code y la auditoría Ponytail se retiraron; su historial está en git y las decisiones de diseño, en `02-DOCS/decisiones/`.

## Decisiones vigentes
- Ordenación: el `DataGrid` marca la flecha, pero ordena el ViewModel sobre la lista filtrada entera y repagina; ordenar en el control solo habría reordenado la página visible.
- Copia de seguridad: `CopiaSeguridadDb` usa `BackupDatabase` en vez de copiar el fichero, y el comando resuelve antes los cambios sin guardar, para que la copia incluya lo último; `CopiaSeguridad` (ViewModels) concentra el diálogo, el destino, la copia y los avisos, y el comando solo conserva el menú y la compuerta.
- Runtime: .NET 10 LTS (TFM `net10.0-windows10.0.19041`) y EF Core 10, porque .NET 8 salió de soporte el 10-nov-2026 y el SDK ya era 10.
- Ningún modelo expone setters públicos ni la UI bindea la entidad: la edición va por el búfer del editor y EF escribe por campo, para proteger las reglas de negocio.
- `AplicarEventos` empareja por `Original`, no por posición ni `Id`, para conservar los hitos al reordenar.
- Cerrado → abierto solo por `Reabrir`; «Oferta aceptada» puede corregirse a otro cierre, pero «Oferta rechazada por mí» no pasa a «Oferta aceptada»; el motivo es obligatorio en los tres cierres negativos, para impedir transiciones inválidas.
- `ResolverCambiosPendientes` consulta el estado EF solo de la solicitud abierta (detached o sin cambios no avisa): un guardado fallido deja esa entidad sucia y debe avisar, pero una fila ajena modificada no debe pedir guardar la que está en el panel.
- `RegistroErrores` nunca lanza y se recorta a 1 MB, para que un fallo al registrar no tumbe la aplicación.
- Los documentos van en `DocumentosSolicitud` como BLOB sin navegación: se leen solo al abrir y el contenido pendiente vive en el editor, para no cargarlos al listar ni perderlos si falla Guardar.
- `Solicitud` no expone `TieneCv`/`TieneCarta`: el nombre del documento se consulta en `NombreOriginalCv`/`NombreOriginalCarta` y la interfaz activa el botón con `AdjuntoCv`/`AdjuntoCarta` del editor, para no duplicar la regla.
- El límite de 2 MB es invariante del almacén: se aplica al adjuntar, migrar y abrir, para tener un solo tope.
- `VerificarColumnas_CubreTodasLasColumnasDelModelo` contrasta modelo y base tras `VerificarColumnasFaltantes`, para detectar columnas nuevas sin registrar.
- Los temporales se limpian al arrancar y al cerrar solo la copia principal, para no borrar documentos abiertos por otra instancia; si el visor no llega a abrirse, `AdjuntosSolicitud` borra su copia. El visor no vuelca tipos desconocidos y acota DOCX/ODT a 10 MB.
- El visor carga el PDF en memoria (`InMemoryRandomAccessStream`) y borra la carpeta temporal del documento al cerrarse: `LoadFromFileAsync` bloquea el fichero hasta que el documento se recolecta y la limpieza fallaba en silencio.
- `MigradorAdjuntos` es idempotente y solo borra un fichero tras copiarlo a la base, para no perder documentos.
- Lo que no se puede migrar (ilegible, mayor de 2 MB o fuera de la carpeta) conserva su ruta y su nombre, sin BLOB y registrado, para reintentarlo en el próximo arranque; las uniones de directorio quedan fuera del modelo de amenaza.
- El resultado de la migración clasifica cada adjunto (migrado, demasiado grande, ausente, ilegible, fuera); el arranque solo avisa de los grandes y repite el registro en cada intento, porque el sistema de ficheros no puede saber si algo cambió.
- La migración reutiliza `LectorAdjuntos.Leer`, para compartir tope de tamaño y `FileShare.Read`.
- `InstanciaUnica` se crea antes de abrir la base: la segunda copia avisa y se cierra, para mantener una sola sesión.
- Ninguna fecha anterior a `FechaSolicitud`; `AplicarFechas` va después de `AplicarRespuesta` y `AplicarEstado`, para no pisar la primera respuesta.
- `IDialogoService` es obligatorio en `MainViewModel`; `DialogosNulos` es solo de los tests y `MainViewModelDePrueba.Crear` lo pone por defecto, para que producción no pueda quedarse sin avisos.
- `Paginar` repone la selección con `SeleccionarSinAviso`, para que la fila resaltada no contradiga la selección.
- La reapertura exige nota (300 caracteres, solo en el hito), no admite «Sin respuesta» como destino y respeta el seguimiento editado; `FechaReapertura` alimenta `DiasProceso`, insignia y borde, para no confundir reapertura con un estado.
- Respuesta de la empresa: cuentan los abiertos salvo Enviada y Sin respuesta, más Descartado y las dos ofertas; «Retirada por mí» no, porque la decide el usuario.
- Cambios sin guardar: Guardar/Descartar/Cancelar al cambiar de fila, Nueva, Duplicar o cerrar; la acción sigue solo si guardó, para no perder ediciones.
- Guardado: `GuardadoSolicitud` valida, aplica el búfer, confirma la reapertura y persiste; `MainViewModel` conserva la compuerta y el cierre del panel, para que TryGuardar no vuelva a ser un método monolítico.
- Cambios pendientes: `CambiosPendientes` pregunta y resuelve Guardar/Descartar/Cancelar; recibe el guardado como delegado porque cerrar el panel y recargar siguen siendo de `MainViewModel`.
- CSV: separador recordado, motivo y reapertura, apóstrofo ante fórmulas o saltos de línea, para neutralizar celdas peligrosas.
- `ExportacionCsv` y `AdjuntosSolicitud` concentran CSV y documentos; `MainViewModel` conserva sus comandos como fachada, para no romper bindings.
- `FechaSolicitud` mueve el hito de envío y el seguimiento solo si coincidían, para no alterar lo editado a mano.
- Atajos: `PropertyChanged` solo en texto y se confirma el control con el foco antes de Ctrl+S/N y cerrar, para no perder la edición en curso.
- `RespuestaEmpresa` y `Notas` siguen siendo texto libre sin límite, porque esa fue la decisión de negocio.
- Los hitos del modelo se guardan en castellano con el prefijo `Reabierta. `; traducirlos al mostrar queda pendiente.
- Enlaces: se rechazan credenciales embebidas y al shell se pasa `AbsoluteUri`, para evitar interpretaciones distintas del URL.
- Modelo de amenaza en `README.md`: app local de un solo usuario, datos en `%APPDATA%` Roaming con ACL heredadas, registro con rutas y SQL, uniones de directorio fuera del modelo y temporales sin cifrar hasta salir.
- Un solo workflow de CI: `dotnet-desktop.yml` se eliminó porque solo duplicaba build y tests; su verificación de formato y su umbral de cobertura del 90 % pasaron a `sonarcloud.yml`, para conservar las dos compuertas sin pagar dos ejecuciones.
- Graphify 0.9.121: el grafo es generado, no se versiona (`graphify-out/` ignorado desde 8.1) y Sonar lo excluye; se actualiza a mano con `graphify update .` y los nombres de comunidad se refrescan con `graphify label . --missing-only --backend=groq` (sin `--backend` no detecta la clave). Trece comunidades conservan el nombre del nodo central y quedan pendientes de bautizar a mano.
- Estructura: las capas viven en `Models/`, `Data/`, `Helpers/`, `Infrastructure/`, `Converters/`, `ViewModels/` y `Views/`; en la raíz solo `App`, `InternalsVisibleTo` y el Núcleo (`CulturaApp`, `Localizacion`, `ManejadorErrores`, `MigradorAdjuntos`). Una carpeta por capa, sin subcarpetas dentro de las capas y con `Views/` plano; carpeta y namespace coinciden en producción (IDE0130 como aviso, desactivado en `GestorSolicitudes.Tests/**`, que conserva `GestorSolicitudes.Tests`). `ClickOnceProfile.pubxml` y `Properties/` los crea Visual Studio.
- Tests: carpetas por capa y en inglés (`Models`, `Data`, `Helpers`, `Infrastructure`, `ViewModels`, `Views`, `Core` para el Núcleo, `Support` y `Architecture`). `FuentesTests` enumera la raíz y cada carpeta de capa con `TopDirectoryOnly`, clasifica los ViewModels por namespace y recorre los tests sin `bin`/`obj`, con canarios para que una mudanza no deje una regla vacía.
- `Helpers` = utilidades puras (nueve ficheros); `Infrastructure` = disco, procesos, preferencias y registro (`InstanciaUnica`, `RegistroErrores`, `PreferenciaCsv`, `PreferenciaIdioma`, `AdjuntosHelper`, `DocumentoDemasiadoGrandeException`, `DocumentoHelper`, `LectorAdjuntos`, `TemporalesAdjuntos` y `Reloj`). `Infrastructure` puede depender de `Models` y `Helpers`; `Models`, `Helpers` y `Data` no pueden depender de ella; ella no depende de `Data`, `Converters`, `ViewModels` ni `Views`. Un canario de `ArquitecturaTests` comprueba que la capa contiene sus tipos.
- El exe autocontenido se configura solo en `Properties/PublishProfiles/PublicacionExeUnico.pubxml`: si `SelfContained` queda en el `PropertyGroup` global, el build infiere `win-x64` y los tests MSIL avisan MSB3270.
- Reloj: `Reloj` (`Infrastructure`) envuelve `System.TimeProvider` y devuelve `DateTimeKind.Unspecified`; solo `Reloj` y la marca de `RegistroErrores` pueden leer la hora del sistema (`DateTime.Today`/`Now`/`UtcNow`), y un test de `FuentesTests` lo vigila. Se mantiene `DateTime` (sin `DateOnly`) porque SQLite y `DatePicker` lo usan.
- `Solicitud` recibe un `TimeProvider` opcional guardado en un campo no mapeado (el constructor de EF usa el del sistema) y calcula `Hoy` con `DateTimeKind.Unspecified`, para conservar `DiasProceso` y `SeguimientoPendiente` como propiedades; `SeguimientoPendienteEn(DateTime)` permite a los helpers usar la fecha del reloj sin depender de `Infrastructure`, y `CrearCopia` conserva el proveedor. Los helpers reciben la fecha como parámetro.
- `MainViewModel`, `SolicitudEdicionViewModel` y `EventoViewModel` reciben un `Reloj` opcional al final; los calendarios del filtro y el editor arrancan con `reloj.Hoy`, y `Nueva`, `Abrir` y `AnadirEvento` le pasan el mismo reloj, para que «hoy» salga de un único punto. Los tests nuevos usan `RelojFijo`.
- `MainViewModelDePrueba.Crear` crea una carpeta temporal si el test no pasa una, para que ningún test escriba en `%TEMP%` real por olvido.
- Descartar vacía el `ChangeTracker` entero: un guardado fallido deja la solicitud modificada y sus hitos y documentos añadidos, y `DocumentosSolicitud` no tiene navegación desde `Solicitud`, así que desenganchar solo la fila abierta dejaría filas fantasma para el siguiente guardado. Un solo contexto por sesión; `EsquemaDb`, `CopiaSeguridadDb` y el migrador usan conexiones propias fuera de la sesión.

## Reglas de cada commit
- `dotnet test` en verde (avisos son errores) y `dotnet format --verify-no-changes`.
- `sonarcloud-gate` local antes de commitear; el gate llega tras el push.
- XAML nuevo: `<Page>` en el csproj; todo texto visible con clave es/en/de.
- Un commit, una idea reversible, mensaje en español; sin push salvo que se pida.
- Cada paso del plan, su commit con su mensaje y su test; no fusiones pasos.
- Toda corrección (bug, issue de Sonar, test en rojo) acaba en su commit `fix: …` al arreglarla, sin pedir permiso.
- Al terminar cada paso, este fichero se actualiza en el mismo commit.
- `TreatWarningsAsErrors`: no dejar miembros sin usar entre commits.

## Puntos de control pendientes
- Cobertura vigente net10 (10-dic-2026): 776 tests verdes; 96,31 % líneas, 89,93 % ramas y 95,34 % métodos con el filtro del CI; se borró el XML net8 antiguo.
- Gate SonarCloud vigente (10-dic-2026): «Sonar way» en OK; cobertura de código nuevo 95,1 %, duplicación 0 %, ratings A; cinco avisos INFO de Roslyn anteriores al plan, sin efecto en el gate.
- Punto de control A (migración y apertura, sin pérdida de rutas ni ficheros y un solo tope de 2 MB): sin registro de ejecución.
- Punto de control B (baseline y esquema general): completado el 8-dic-2026. 765 tests verdes, cobertura net10 95,78 % líneas / 90,05 % ramas; `Evento` y su tabla entran en el guardián de esquema.
- Punto de control C (historial): completado el 8-dic-2026. El borrado de hitos persistidos exige confirmación por `IDialogoService`; cancelar conserva el búfer y confirmar espera a Guardar.
- Punto de control D (paginación): completado el 8-dic-2026. `Paginador` concentra el recorte y `PuedeRetroceder` deriva de `PuedeIrAInicio`.
- Punto de control E (historial persistente): completado el 8-dic-2026. `Reapertura` guarda fecha, estados, cierre, motivo, nota y descripción independiente del hito; borrar el hito no elimina el resumen.

## Fuera del plan
- Hallazgo 6 (CI duplicado) resuelto; queda la protección de rama en GitHub (marcar `SonarCloud / build` como check obligatorio y retirar `CI / build`).
- CI: un solo workflow con `permissions: contents: read`, acciones fijadas por SHA (con el tag en comentario), `persist-credentials: false`, SDK leído de `global.json`, `dotnet-sonarscanner` en 12.1.0 y el token leído de `$env:SONAR_TOKEN`, para que permisos y versiones no deriven y el secreto no se interpole en el script.
- Vista previa de imágenes en el visor.
- Seguimiento `FechaReapertura + 7` puede caer en el pasado.
- Hitos como valores únicos traducidos al mostrar.
- La preferencia del separador CSV se guarda aunque se cancele.
- `Paginador.PuedeIrAInicio` y `PuedeRetroceder` son la misma expresión: derivar una de la otra.
- El embudo ya vive en `EmbudoViewModel`; `MainViewModel` conserva sus bindings como fachada. Guardado, reapertura, CSV, documentos y copia de seguridad también están extraídos; lo que queda es coordinación (selección, guardián de cambios, recarga, filtros y orden) y su límite está en el paso 4.6 del plan.
- Los tests existentes usan `DateTime.Today` unas 100 veces y las candidaturas cargadas de la base calculan con el reloj del sistema, no con el inyectado; solo afecta a los tests que usan `RelojFijo`.
- Mejora de la migración de adjuntos.
- Probar a mano el desplegable de motivos al pasar de «Descartado» a «Retirada».
- Subdividir `Views/` en `Windows/` y `Controls/`.
