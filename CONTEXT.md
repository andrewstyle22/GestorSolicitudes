# Estado del proyecto

Plan en curso: `02-DOCS/plan-refactor-time.md` (leer solo la sección en curso). Los planes completados (reorganización en carpetas y Helpers incluidos), las revisiones de clean code y la auditoría Ponytail se retiraron; su historial está en git.

## Etapas Ponytail
- ✅ A: guardado, navegación, errores y atajos (A.0–A.11).
- ✅ B: límite de 2 MB (B.1).
- ✅ C: instancia única y fechas (C.1–C.5).
- ✅ D: detalles menores (D.1–D.3).
- ✅ E: documentos en la base de datos (E.1–E.16).
- ✅ F: documentación y cierre (F.1–F.4).

## Etapas Seguridad
- ✅ S0: preparación (S0.1).
- ✅ S1: temporales y arranque (S1.1 ✅, comprobado a mano el 2026-11-30).
- ✅ S2: migración de adjuntos antiguos (S2.1–S2.3; S2.2 ✅, comprobado a mano el 2026-11-30 con 2 MB + 1 y dos arranques).
- ✅ S3: apertura de documentos guardados (S3.1).
- ✅ S4: exportación CSV (S4.1).
- ✅ S5.1: enlaces con credenciales embebidas.
- ✅ S5.2: forma canónica al shell.
- ✅ S6: documentación y cierre (S6.1–S6.2).

## Etapas Reorganización
- ✅ C0: preparación (C0.1).
- ✅ C1: preparar los tests (C1.1).
- ✅ C2: Models y Data (C2.1).
- ✅ C3: Helpers (C3.1).
- ✅ C4: Converters, ViewModels y Views (C4.1–C4.2).
- ✅ C5: tests por capa (C5.1–C5.3 ✅).
- ✅ C6: cierre (C6.1–C6.3 ✅).

## Etapas Reorganización de Helpers
- ✅ H0: preparación (H0.1).
- ✅ H1: regla de arquitectura de la capa `Infrastructure` (H1.1).
- ✅ H2.1: `RegistroErrores` e `InstanciaUnica` en `Infrastructure`.
- ✅ H2.2: preferencias (`PreferenciaCsv`, `PreferenciaIdioma`) en `Infrastructure`.
- ✅ H2.3: adjuntos.
- ✅ H3: que la capa no quede vacía (H3.1).
- ✅ H4: tests (H4.1 dividir la carpeta de soporte ✅, H4.2 agrupar los tests de `Infrastructure` ✅).
- ✅ H5: cierre (H5.1 documentación ✅, H5.2 grafo y Sonar ✅).

El plan `02-DOCS/plan-refactor-helpers.md` queda terminado. Pendiente aparte: el punto de control A (ver «Puntos de control pendientes») y, cuando se decida, el CI (ver «Fuera del plan»).

## Etapas Reloj
- ✅ T0: preparación (T0.1).
- ✅ T1: el reloj centralizado (T1.1).
- ✅ T2: `Solicitud` con `TimeProvider` (T2.1).
- ✅ T3: helpers con la fecha explícita (T3.1).
- ✅ T4: ViewModels con el reloj (T4.1).
- ✅ T5: vigilancia de fechas (T5.1).
- ✅ T6.1: documentación del reloj (README, AGENTS y decisión).
- ✅ T6.2: actualizar el grafo y pasada final de sonarcloud-gate.

El plan `02-DOCS/plan-refactor-time.md` está en curso: solo queda T6.2. Solo `Reloj` y la marca de `RegistroErrores` pueden leer la hora del sistema (`DateTime.Today`/`Now`/`UtcNow`); el resto recibe el día.

## Siguiente paso concreto
T6.2: `graphify update .` a mano y `sonarcloud-gate`.

## Decisiones vigentes
- Ningún modelo expone setters públicos ni la UI bindea la entidad: la edición va por el búfer del editor y EF escribe por campo, para proteger las reglas de negocio.
- `AplicarEventos` empareja por `Original`, no por posición ni `Id`, para conservar los hitos al reordenar.
- Cerrado → abierto solo por `Reabrir`; «Oferta aceptada» puede corregirse a otro cierre, pero «Oferta rechazada por mí» no pasa a «Oferta aceptada»; el motivo es obligatorio en los tres cierres negativos, para impedir transiciones inválidas.
- `ResolverCambiosPendientes` mira también `ChangeTracker.HasChanges()`: un guardado fallido deja la entidad sucia y debe avisar.
- `RegistroErrores` nunca lanza y se recorta a 1 MB, para que un fallo al registrar no tumbe la aplicación.
- Ninguna fecha de producción sale de `DateTime.Today`/`Now`/`UtcNow`: un test textual lo prohíbe y solo exime `Reloj` y `RegistroErrores`, para que el orden del día tenga un único origen.
- Los documentos van en `DocumentosSolicitud` como BLOB sin navegación: se leen solo al abrir y el contenido pendiente vive en el editor, para no cargarlos al listar ni perderlos si falla Guardar.
- `Solicitud` no expone `TieneCv`/`TieneCarta`: el nombre del documento se consulta en `NombreOriginalCv`/`NombreOriginalCarta` y la interfaz activa el botón con `AdjuntoCv`/`AdjuntoCarta` del editor, para no duplicar la regla.
- El límite de 2 MB es invariante del almacén: se aplica al adjuntar, migrar y abrir, para tener un solo tope.
- `VerificarColumnas_CubreTodasLasColumnasDelModelo` contrasta modelo y base tras `VerificarColumnasFaltantes`, para detectar columnas nuevas sin registrar.
- Los temporales se limpian al arrancar y al cerrar solo la copia principal, para no borrar documentos abiertos por otra instancia; el visor no vuelca tipos desconocidos y acota DOCX/ODT a 10 MB.
- El visor carga el PDF en memoria (`InMemoryRandomAccessStream`) y borra la carpeta temporal del documento al cerrarse: `LoadFromFileAsync` bloquea el fichero hasta que el documento se recolecta y la limpieza fallaba en silencio.
- `MigradorAdjuntos` es idempotente y solo borra un fichero tras copiarlo a la base, para no perder documentos.
- Lo que no se puede migrar (ilegible, mayor de 2 MB o fuera de la carpeta) conserva su ruta y su nombre, sin BLOB y registrado, para reintentarlo en el próximo arranque; las uniones de directorio quedan fuera del modelo de amenaza.
- La migración reutiliza `LectorAdjuntos.Leer`, para compartir tope de tamaño y `FileShare.Read`.
- `InstanciaUnica` se crea antes de abrir la base: la segunda copia avisa y se cierra, para mantener una sola sesión.
- Ninguna fecha anterior a `FechaSolicitud`; `AplicarFechas` va después de `AplicarRespuesta` y `AplicarEstado`, para no pisar la primera respuesta.
- `Paginar` repone la selección con `SeleccionarSinAviso`, para que la fila resaltada no contradiga la selección.
- La reapertura exige nota (300 caracteres, solo en el hito), no admite «Sin respuesta» como destino y respeta el seguimiento editado; `FechaReapertura` alimenta `DiasProceso`, insignia y borde, para no confundir reapertura con un estado.
- Respuesta de la empresa: cuentan los abiertos salvo Enviada y Sin respuesta, más Descartado y las dos ofertas; «Retirada por mí» no, porque la decide el usuario.
- Cambios sin guardar: Guardar/Descartar/Cancelar al cambiar de fila, Nueva, Duplicar o cerrar; la acción sigue solo si guardó, para no perder ediciones.
- CSV: separador recordado, motivo y reapertura, apóstrofo ante fórmulas o saltos de línea, para neutralizar celdas peligrosas.
- `FechaSolicitud` mueve el hito de envío y el seguimiento solo si coincidían, para no alterar lo editado a mano.
- Atajos: `PropertyChanged` solo en texto y se confirma el control con el foco antes de Ctrl+S/N y cerrar, para no perder la edición en curso.
- `RespuestaEmpresa` y `Notas` siguen siendo texto libre sin límite, porque esa fue la decisión de negocio.
- Los hitos del modelo se guardan en castellano con el prefijo `Reabierta. `; traducirlos al mostrar queda pendiente.
- Enlaces: se rechazan credenciales embebidas y al shell se pasa `AbsoluteUri`, para evitar interpretaciones distintas del URL.
- Modelo de amenaza en `README.md`: app local de un solo usuario, datos en `%APPDATA%` Roaming con ACL heredadas, registro con rutas y SQL, uniones de directorio fuera del modelo y temporales sin cifrar hasta salir.
- El CI queda fuera del plan (opción C): hay que decidir si se borra `dotnet-desktop.yml` antes de endurecer los workflows.
- Graphify: `graphify-out/` está en `.gitignore` pero sigue versionado (se actualiza a mano con `graphify update .`); Sonar lo excluye.
- Reorganización en carpetas: las capas viven en `Models/`, `Data/`, `Helpers/`, `Converters/`, `ViewModels/` y `Views/`; en la raíz solo `App`, `InternalsVisibleTo` y el Núcleo (`CulturaApp`, `Localizacion`, `ManejadorErrores`, `MigradorAdjuntos`). Carpetas y namespaces coinciden en producción; los tests mantienen `GestorSolicitudes.Tests`. La reorganización de `Helpers` en una capa de infraestructura está en `plan-refactor-helpers.md`.
- Reorganización en carpetas: una carpeta por capa, sin subcarpetas dentro de las capas y `Views/` plano, para no inventar estructura antes de tiempo.
- Reorganización en carpetas: los namespaces de producción no cambian; los tests mantienen `GestorSolicitudes.Tests`, con IDE0130 desactivado solo para `GestorSolicitudes.Tests/**`.
- Reorganización en carpetas: `Helpers/` se quedó con 18 ficheros; se separa en `plan-refactor-helpers.md`.
- Reorganización en carpetas: las carpetas de test van en inglés (`Models`, `Data`, `Helpers`, `ViewModels`, `Views`, `Core` para el Núcleo e `Infrastructure`).
- Reorganización en carpetas: `ClickOnceProfile.pubxml` y `Properties/` los crea Visual Studio con el proyecto; no forman parte del árbol del plan.
- Reorganización en carpetas: `FuentesTests` se hace independiente de la estructura antes de mover nada e IDE0130 se activa al final, para que las reglas no pasen vacías.
- Reorganización en carpetas: `FuentesTests` enumera la raíz y cada carpeta de capa con `TopDirectoryOnly`, clasifica los ViewModels por namespace y recorre los tests sin `bin`/`obj`, con tests canario, para que las mudanzas no dejen una regla vacía.
- IDE0130 se activa como aviso en producción (namespace = carpeta) y se desactiva en `GestorSolicitudes.Tests/**` porque los tests se agrupan por capa y conservan su namespace. Tras activarlo, `dotnet build` compila con 0 avisos.
- Helpers: capa plana nueva `Infrastructure` (`GestorSolicitudes.Infrastructure`, un solo nivel de namespace) con `InstanciaUnica`, `RegistroErrores`, `PreferenciaCsv`, `PreferenciaIdioma`, `AdjuntosHelper`, `DocumentoDemasiadoGrandeException`, `DocumentoHelper`, `LectorAdjuntos` y `TemporalesAdjuntos`; en `Helpers` quedan nueve utilidades puras. Criterio: Helpers = utilidades puras; Infrastructure = disco, procesos, preferencias y registro.
- Helpers: `Infrastructure` puede depender de `Models` y `Helpers`; `Models`, `Helpers` y `Data` no pueden depender de `Infrastructure`; `Infrastructure` no depende de `Data`, `Converters`, `ViewModels` ni `Views`. Aquí sí cambian los namespaces de los ficheros movidos y los `using` de sus consumidores.
- Helpers: la regla de `ArquitecturaTests` se escribe antes de mover nada y un test canario impide que la capa quede vacía.
- Helpers: el canario de H3.1 comprueba que `Infrastructure` contiene sus nueve tipos y que `FicherosDeCodigo()` la lee, así que su regla ya no lleva `WithoutRequiringPositiveResults()` y una mudanza no puede dejar una regla vacía.
- Helpers: los tests de la capa van a `GestorSolicitudes.Tests/Infrastructure/`; la carpeta de soporte de los tests que se llamaba igual se divide en `Support/` (`DialogoFalso`, `TestDb`, `ViewModelTestExtensions`) y `Architecture/` (`ArquitecturaTests`).
- El exe autocontenido se configura solo en `Properties/PublishProfiles/PublicacionExeUnico.pubxml`: si `SelfContained` queda en el `PropertyGroup` global, el build infiere `win-x64` y los tests MSIL avisan MSB3270.
- Plan del reloj: `Reloj` (`Infrastructure`) envuelve `System.TimeProvider` y devuelve `DateTimeKind.Unspecified`; `Solicitud` recibe un `TimeProvider` opcional no mapeado para conservar `DiasProceso` y `SeguimientoPendiente` como propiedades; se mantiene `DateTime` (sin `DateOnly`) porque SQLite y `DatePicker` lo usan; `RegistroErrores` conserva `DateTime.Now` como excepción documentada y los tests nuevos usan `RelojFijo`.
- `Solicitud` guarda su `TimeProvider` en un campo no mapeado (el constructor de EF usa el del sistema) y calcula `Hoy` con `DateTimeKind.Unspecified`; `SeguimientoPendienteEn(DateTime)` permite a los helpers usar la fecha del reloj sin depender de `Infrastructure`, y `CrearCopia` conserva el proveedor.
- `MainViewModel`, `SolicitudEdicionViewModel` y `EventoViewModel` reciben un `Reloj` opcional al final; los calendarios del filtro y el editor arrancan con `reloj.Hoy`, y `Nueva`, `Abrir` y `AnadirEvento` le pasan el mismo reloj (y su `Proveedor` a `Solicitud`), para que «hoy» salga de un único punto.

## Reglas de cada commit
- `dotnet test` en verde (avisos son errores) y `dotnet format --verify-no-changes`.
- `sonarcloud-gate` local antes de commitear; el gate llega tras el push.
- XAML nuevo: `<Page>` en el csproj; todo texto visible con clave es/en/de.
- Un commit, una idea reversible, mensaje en español; sin push salvo que se pida.
- Cada paso del plan, su commit con su mensaje y su test; no fusiones pasos.
- Al terminar cada paso, este fichero se actualiza en el mismo commit.

## Puntos de control pendientes
- Punto de control A (migración y apertura, sin pérdida de rutas ni ficheros y un solo tope de 2 MB): sin registro de ejecución.
- Punto de control del reloj (T4.1): crear una candidatura, añadir un evento, cerrar y reabrir en Windows; las fechas deben ser hoy y una base existente no debe cambiar.
- `TreatWarningsAsErrors`: no dejar miembros sin usar entre commits.

## Fuera del plan
- Hallazgo 6 (CI duplicado) y protección de rama en GitHub.
- Vista previa de imágenes en el visor.
- Seguimiento `FechaReapertura + 7` puede caer en el pasado.
- Hitos como valores únicos traducidos al mostrar.
- La preferencia del separador CSV se guarda aunque se cancele.
- Endurecimiento de los workflows del CI (`permissions: contents: read`, `persist-credentials: false`, acciones fijadas por SHA, versión fija de `dotnet-sonarscanner`, `SONAR_TOKEN` solo por entorno, SDK de `global.json` alineado), después de decidir si se borra `dotnet-desktop.yml` (duplicado de `sonarcloud.yml`); si se borra, revisar la protección de rama en GitHub.
- `DialogosNulos` es el valor por defecto del constructor de `MainViewModel` y escribe un `Debug.WriteLine`; lo correcto es hacer el servicio obligatorio y mover `DialogosNulos` a los tests (hay unos 149 `new MainViewModel(` en los tests: usar un helper).
- `Paginador.PuedeIrAInicio` y `PuedeRetroceder` son la misma expresión: derivar una de la otra.
- `MainViewModel` tiene más de 1400 líneas. Una clase `partial` no lo resuelve; candidatos a extraer: `EmbudoViewModel`, paginación, flujo de guardado y reapertura, exportación CSV y documentos.
- Mejora de la migración de adjuntos.
- Probar a mano el desplegable de motivos al pasar de «Descartado» a «Retirada».
