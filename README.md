# Gestor de candidaturas

Aplicación de escritorio para llevar el control de las ofertas de empleo a las que te inscribes:
a quién, cuándo, qué te contestaron y cuándo toca volver a insistir.

## Stack

- **.NET 10** + **WPF** (MVVM)
- **Entity Framework Core 10** sobre **SQLite** (fichero local, sin servidor)
- **CommunityToolkit.Mvvm** para `ObservableObject` y `RelayCommand` por generadores de código
- **Hardcodet.NotifyIcon.Wpf** para el icono y los avisos de la bandeja del sistema
- Barras WPF nativas para la gráfica de embudo (mensual, semanal o diaria; sin dependencia de gráficos)

## Cómo ejecutarlo

Desde la raíz del repositorio:

```bash
dotnet restore
dotnet run
```

O abre `GestorSolicitudes.csproj` en Visual Studio y pulsa F5.

La base de datos se crea sola en el primer arranque en:

```
%APPDATA%\GestorSolicitudes\solicitudes.db
```

Está fuera de `bin/` a propósito: puedes recompilar, mover o reinstalar la app sin perder los datos.
Ese fichero `.db` es todo tu histórico, así que cópialo de vez en cuando a OneDrive o a un pendrive.
En el arranque, la app añade con un `ALTER TABLE` las columnas nuevas que no existan en una base
ya creada por una versión anterior (porque `EnsureCreated()` no versiona el esquema).

Solo puede haber **una copia abierta** a la vez: si lanzas la aplicación otra vez, la segunda copia
avisa a la primera, que se trae al frente (aunque esté minimizada o solo en la bandeja), y se cierra
sin abrir la base.

Si algo falla de forma inesperada en la interfaz, la app **no se cierra**: muestra un aviso con el
mensaje y la ruta del registro, y apunta el detalle en `%APPDATA%\GestorSolicitudes\errores.log`. El
fichero se recorta a 1 MB, así que no crece sin límite.

## Tests

```bash
dotnet test
```

xUnit sobre el código que admite pruebas sin abrir ventanas: validaciones y modelo de `Solicitud`,
helpers (enum → texto, CSV, adjuntos, columnas visibles), la localización (cobertura y paridad de claves
entre los tres idiomas), el `AppDbContext` contra una base SQLite temporal,
la verificación de columnas del arranque y la lógica del ViewModel (filtros, métricas, estadísticas,
embudo, paginación, ordenación, adjuntos, diálogos, copia de seguridad y CSV).
Los tests construyen las candidaturas con `SolicitudBuilder` y el helper `RellenarObligatorios`, y
cubren el búfer de edición (`SolicitudEdicionViewModel`) y la ida y vuelta del historial con
`Include` al guardar.
También corre **ArchUnitNET**: reglas de arquitectura que vigilan que las capas solo dependan
"hacia abajo" (lo típico: los ViewModels no tocan las Vistas, las Vistas solo se usan desde el
arranque). Un using de más a una capa prohibida, o un `MessageBox` colado en un ViewModel, se cae
en el CI.
La app se abre a los tests con `[assembly: InternalsVisibleTo("GestorSolicitudes.Tests")]` y el
ViewModel se construye con un contexto apuntando a una base temporal, para no tocar tu histórico.
La comprobación vigente contiene **776 tests** verdes en `net10.0-windows10.0.19041`.
El CI de GitHub Actions corre en `windows-latest`: compila, exige `dotnet format`, ejecuta
`dotnet test` con umbral del 90 % de líneas y lanza el análisis de SonarCloud sobre la rama del PR.

## Qué se guarda de cada candidatura

**La oferta**: empresa, puesto, enlace directo (con botón para abrirlo en el navegador), portal de
origen, vía de contacto (cómo llegó el contacto: aplicación directa, recruiter, referido, networking,
feria de empleo...), ubicación, modalidad, tecnologías pedidas, horquilla salarial, tu pretensión, un
nivel de interés del 1 al 5 (con un desplegable) y los requisitos del cargo (con botón *Leer*
que los abre en una ventana más grande, con texto seleccionable y scroll, para leerlos con comodidad).

**El proceso**: estado dentro del embudo, fecha de envío, fecha de la primera contestación, día de
la entrevista, fecha de cierre, fecha de próximo seguimiento y el texto de la respuesta de la empresa. Al marcar el
estado como un cierre negativo —*Descartado por la empresa*, *Retirada por mí* u *Oferta rechazada por mí*—
aparece un desplegable **obligatorio** con el motivo, filtrado por estado: motivos de la empresa
(salario, experiencia insuficiente, otro candidato, ajuste cultural, puesto cancelado u otro) o
propios (aceptaste otra oferta, modalidad o ubicación, ya no te interesa, salario u otro). Si no lo
sabes, se preselecciona *No indicado*. Es el dato que con suficientes candidaturas mejor dice qué ajustar.
Si dejas el próximo seguimiento en blanco, al guardar se propone automáticamente una fecha 7 días
después del envío (o de la reapertura, si la hubo), para que el aviso de "seguimiento pendiente" no
dependa de que te acuerdes de rellenarlo a mano.

**El contacto**: nombre, email y teléfono del recruiter o la persona técnica.

**El historial**: una lista de hitos con fecha y tipo (llamada, prueba técnica, entrevista, oferta,
rechazo...). Esto es lo que hace que funcione cuando un proceso tiene tres entrevistas en vez de una:
el campo "día de la entrevista" te da la próxima de un vistazo y el historial guarda todas.

**Los documentos**: el CV y la carta de presentación concretos que enviaste a cada oferta. Al pulsar
*Adjuntar* se guardan **dentro de la base de datos**, no como ficheros sueltos, con el nombre original
que elegiste y un máximo de **2 MB** por documento; el original ya no hace falta, así que puedes
moverlo o borrarlo. El contenido se lee solo al abrir el documento y se copia a
`%TEMP%\GestorSolicitudes\adjuntos` para el visor; esa carpeta la vacía la copia principal al arrancar
y al cerrar. Se
borran junto con la candidatura, o si cancelas una candidatura nueva sin llegar a guardarla. Al
sustituir o quitar uno, el cambio no se aplica hasta que guardas: si cancelas, la candidatura sigue
teniendo su documento. Las bases de versiones anteriores, que guardaban ficheros en
`%APPDATA%\GestorSolicitudes\adjuntos`, se migran solas en el primer arranque si el fichero no supera
los 2 MB; los mayores quedan pendientes, con un aviso y sin borrar el original.

## Detalles que quizá no se vean a simple vista

- Las filas con **seguimiento vencido** (la fecha de próximo seguimiento ya pasó y el proceso sigue
  abierto) se pintan en ámbar, y hay un filtro para ver solo esas. Es el disparador para escribir
  el clásico "¿hay alguna novedad sobre el proceso?".
- La cabecera calcula **tasa de respuesta** y **media de días hasta la primera contestación**. Con
  treinta o cuarenta candidaturas esos dos números te dicen bastante sobre si el CV está filtrando
  bien o si estás disparando a ofertas equivocadas.
- La interfaz está en **español, inglés y alemán**, con un selector de banderas en la cabecera. El
  cambio es inmediato —textos, fechas y números incluidos— y no hace falta reiniciar. La preferencia
  se guarda en `%APPDATA%\GestorSolicitudes\idioma.txt`; en el primer arranque, si no hay
  preferencia, se detecta el idioma del sistema y todo lo que no sea inglés o alemán cae a español.
- Los **estados** abiertos son *Enviada*, *En revisión*, *Prueba técnica*, *Entrevista RR. HH.*,
  *Entrevista técnica*, *Entrevista final*, *Oferta recibida* y *Sin respuesta*; los cerrados,
  *Oferta aceptada*, *Oferta rechazada por mí*, *Descartado por la empresa* y *Retirada por mí*.
  *Reabierta* no es un estado: es la acción de devolver un proceso cerrado a uno abierto.
- Las candidaturas cerradas se muestran en gris, y el filtro *Solo abiertas* las esconde.
- **Duplicar** (en el panel de detalle de una candidatura ya guardada) crea una candidatura nueva con
  los mismos datos de la oferta —empresa, puesto, ubicación, tecnologías, salario, interés— pero sin
  fechas de proceso, contacto ni documentos. La copia queda enlazada a la candidatura de origen para
  rastrear reaplicaciones: pensado para volver a la misma empresa en otro puesto o a una oferta calcada.
- La columna **Días** de la tabla cuenta desde el envío mientras el proceso sigue abierto; en cuanto
  lo cierras se congela y muestra cuánto duró en total hasta la fecha de cierre. Si la candidatura
  se reabrió, cuenta desde la última reapertura y el tooltip muestra el total desde el envío.
- **Reabrir una candidatura cerrada**: al cambiar el estado de una cerrada a uno abierto, la app pide
  confirmación y una **nota obligatoria** (máximo 300 caracteres), limpia el cierre y el motivo,
  guarda la fecha de reapertura y añade un hito *Reapertura* con el cierre anterior y la nota. Respeta
  el próximo seguimiento que hayas editado en ese guardado (si no, propone +7 días). Desde *Oferta
  aceptada* la confirmación es reforzada, y no se puede reabrir a *Sin respuesta*. Las reabiertas
  llevan la insignia ↻ junto al estado, un borde magenta en la fila, una franja informativa en
  *Seguimiento* y un filtro *Reabiertas*.
- **Cambios sin guardar**: si cambias de fila, pulsas *Nueva* o *Duplicar* o cierras la ventana con
  el editor abierto, la app pregunta si quieres guardar, descartar o cancelar. Si eliges *Guardar*,
  la acción pedida sigue solo cuando el guardado termina bien.
- **Cambiar la fecha de envío** mueve con ella el hito *Solicitud enviada* y el seguimiento
  propuesto, pero solo si seguían en la fecha anterior; lo que hayas editado a mano no se toca. El
  seguimiento no se mueve si la candidatura se reabrió.
- **Las fechas tienen que ser coherentes**: la primera respuesta, la entrevista, el cierre y el
  próximo seguimiento no pueden ser anteriores a la fecha de envío. Si lo son, el aviso de guardado
  nombra el campo que hay que corregir.
- **Salir de *Sin respuesta***: si el estado nuevo es una respuesta de la empresa (cualquier estado
  abierto salvo *Enviada* y *Sin respuesta*, y también *Descartado por la empresa*, *Oferta aceptada*
  y *Oferta rechazada por mí*), la app rellena con hoy la fecha de la primera contestación, si falta,
  y añade un hito *Respuesta*. *Retirada por mí* no cuenta, porque la decides tú.
- Al guardar una candidatura nueva a una empresa y puesto que ya existen, la app avisa del estado y
  el motivo de la anterior, sin impedir el guardado.
- La tabla muestra además **Seguimiento** (la próxima fecha de contacto) e **Interés** en estrellas,
  y todas sus columnas se pueden ordenar clicando la cabecera.
- El botón **Ver todas** junto al campo *Empresa* filtra la lista a todas las candidaturas de esa
  empresa, reutilizando la búsqueda de texto.
- El panel de detalle está en **tres pestañas** —*Oferta*, *Seguimiento* y *Adjuntos e historial*—
  para no tener que hacer scroll de quince bloques seguidos: *Empresa* y *Puesto* quedan siempre a la
  vista arriba y los botones de *Eliminar/Duplicar/Cancelar/Guardar* abajo. La pestaña activa se
  conserva mientras la app sigue abierta; al arrancar se abre en *Oferta*.
- **Exportar CSV** (menú *Guardar* de la cabecera) pregunta el separador (`;`, `,` o tabulador) y lo recuerda en
  `%APPDATA%\GestorSolicitudes\csv.txt`; escribe UTF-8 con BOM, así que Excel en español abre el
  fichero en columnas directamente sin el asistente de importación. Incluye el motivo de cierre
  (traducido) y la fecha de reapertura. Los textos que empiezan por `=`, `+`, `-`, `@`, tabulador o
  retorno de carro llevan un apóstrofo delante para que la hoja de cálculo no los trate como
  fórmulas. No incluye todos los campos: faltan `Requisitos`, `Origen`, `ContactoTelefono` y los
  nombres de los documentos.
- **Copia de seguridad** (menú *Guardar* de la cabecera): guarda la base entera —candidaturas, historial y
  documentos— en el fichero `.db` que elijas. Antes pregunta qué hacer con los cambios sin guardar,
  para que la copia incluya lo último, y usa el respaldo de SQLite, así que no hay que cerrar la app.
- La fila de filtros lleva el **buscador** a la izquierda, con el texto *Buscar...* mientras está
  vacío, y el grupo *Columnas*, *Estados* y las dos casillas pegado al borde derecho. El botón
  *Columnas* abre una lista con casillas para mostrar u ocultar *Días*, *1ª respuesta*, *Entrevista*,
  *Seguimiento*, *Interés* y *Portal*; *Empresa*, *Puesto*, *Estado* y *Enviada* no se pueden
  ocultar. La lista se cierra al pulsar fuera y la elección se recuerda en
  `%APPDATA%\GestorSolicitudes\columnas.txt`.
- **La tabla está paginada**: por defecto enseña las diez primeras filas, con un desplegable para
  poner 5, 10, 20 o 30 por página y cuatro flechas —primera, anterior, siguiente y última— que se
  deshabilitan solas cuando no hay a dónde ir. Al lado, el rango (`1-10 de 47`). WPF no pagina las
  listas por sí solo, así que el recorte se hace en el ViewModel; al pinchar la cabecera de una
  columna, el ViewModel ordena la lista filtrada entera y vuelve a paginar, no solo la página que
  se ve. La exportación a CSV sigue sacando la lista entera.
- **Icono en la bandeja del sistema**: cerrar la ventana (la X o Alt+F4) termina la aplicación del
  todo; el menú del icono permite reabrir la ventana, comprobar seguimientos y *Salir*. Mientras la
  app está abierta, cada 5 minutos (y a los pocos segundos de arrancar) revisa si hay seguimientos
  vencidos y avisa con un globo junto al reloj de Windows. Cada candidatura avisa una sola vez por
  sesión.
- **Gráfica de embudo** (botón *Gráfico* de la cabecera): enviadas → respondidas → entrevistas →
  ofertas de los últimos 12 periodos, contadas por el historial (hito "Solicitud enviada", primera
  contestación, hitos de entrevista y de oferta), así cada barra cuenta lo que pasó en ese periodo. El
  desplegable *Agrupar por* cambia la granularidad entre mes, semana (lunes a domingo) y día, y las
  flechas ◀ ▶ desplazan la ventana de doce periodos hacia atrás y hacia delante, con el botón *Hoy*
  para volver al periodo actual de un clic. El rango va de la primera solicitud a hoy: no se puede
  avanzar al futuro (no hay datos) ni retroceder más allá de la primera candidatura. Se refresca
  sola si guardas o borras candidaturas mientras está abierta.
- Atajos: `Ctrl+N` nueva candidatura, `Ctrl+S` guardar. Funcionan aunque el cursor siga dentro de un
  campo: no hace falta salir de él para que el texto llegue al borrador.

## Qué no hacer una vez (lección aprendida)

El icono de la bandeja usa `System.Drawing`, por eso el proyecto tiene `UseWindowsForms=true` además
de WPF. Para no arrastrar el infierno de ambigüedades (`Application`, `MessageBox`, `Color`...),
el `.csproj` quita los usings implícitos de WinForms y de `System.Drawing` con `<Using Remove=...>`.

## Estructura

Las capas están en su carpeta y el namespace coincide con ella en producción: `Models/`, `Data/`,
`Helpers/`, `Infrastructure/`, `Converters/` → `ViewModels/` → `Views/`. En la raíz solo quedan
`App.xaml(.cs)`, `InternalsVisibleTo.cs` y el Núcleo (`CulturaApp.cs`, `Localizacion.cs`,
`ManejadorErrores.cs`, `MigradorAdjuntos.cs`), que es el único que construye Vistas. Las carpetas con
contenido son además `Resources/` (el icono), `GestorSolicitudes.Tests/` (con una carpeta por capa),
`02-DOCS/` (decisiones de diseño) y `.opencode/skills/` (instrucciones para los agentes).
Lo vigila ArchUnitNET: las capas solo dependen hacia abajo, así que una utilidad pura nueva va en
`Helpers/`, lo que toca disco, procesos, preferencias o registro va en `Infrastructure/`, y un `using`
a `Views` dentro de un ViewModel tumba el CI.

```
Models/Solicitud.cs, Models/Evento.cs, Models/DatosOferta.cs, Models/Enumeraciones.cs → modelo, datos de oferta y enums con [Description]
Models/DocumentosSolicitud.cs → CV y carta de cada candidatura en la base de datos (una fila por candidatura)
Models/Reapertura.cs → historial persistente de reaperturas, independiente del hito editable
Models/EstadoSolicitudExtensiones.cs → estados cerrados y motivos de cierre permitidos por estado
Models/EmbudoPeriodo.cs → periodo del embudo
Data/AppDbContext.cs → SQLite: EnsureCreated, DbSets y mapeo del modelo
Data/EsquemaDb.cs → ALTER TABLE de las columnas nuevas en bases creadas por versiones antiguas
Data/CopiaSeguridadDb.cs → copia de la base con el respaldo de SQLite para el menú Guardar de la cabecera
Localizacion.cs → fachada del idioma: idioma activo, textos y cambio de idioma
CulturaApp.cs → cultura del hilo, lenguaje de WPF y recursos de texto al aplicar un idioma
ManejadorErrores.cs → registra la excepción y avisa al usuario con la ruta del registro
MigradorAdjuntos.cs → pasa al arranque los adjuntos en disco de versiones anteriores a la base de datos
InternalsVisibleTo.cs → metadato del ensamblado para los tests

Infrastructure/InstanciaUnica.cs → mutex de copia única y aviso a la ventana ya abierta
Infrastructure/RegistroErrores.cs → registro de errores no controlados en %APPDATA%\...\errores.log, recortado a 1 MB
Infrastructure/PreferenciaIdioma.cs → idioma guardado en %APPDATA%\...\idioma.txt (o el del sistema)
Infrastructure/PreferenciaCsv.cs → separador del CSV guardado en %APPDATA%\...\csv.txt
Infrastructure/Reloj.cs → el «hoy» de toda la aplicación (envuelve TimeProvider)
Infrastructure/AdjuntosHelper.cs → límite de 2 MB y carpeta de los adjuntos antiguos que usa la migración
Infrastructure/LectorAdjuntos.cs → lee un documento respetando el límite de 2 MB antes de reservar memoria
Infrastructure/DocumentoDemasiadoGrandeException.cs → error del documento que supera el límite
Infrastructure/TemporalesAdjuntos.cs → copia los documentos a %TEMP% para el visor y limpia la carpeta al arrancar y al cerrar
Infrastructure/DocumentoHelper.cs → extrae el texto de DOCX/ODT para el visor de adjuntos

Helpers/Traducciones.cs → diccionarios es/en/de y Texto (en Helpers, para que los helpers traduzcan)
Helpers/EnumHelper.cs → enum → texto traducido (cae a [Description] si falta la clave)
Helpers/ColumnasHelper.cs → lee/escribe las columnas visibles en %APPDATA%\...\columnas.txt
Helpers/Paginador.cs → recorte puro de una lista a la página actual (rango y flechas)
Helpers/TextoHelper.cs → escapa los campos del CSV y normaliza el texto de la búsqueda (minúsculas sin tildes)
Helpers/CsvExportador.cs → exportación CSV pura (cabecera + filas)
Helpers/EmbudoHelper.cs → lógica del embudo (máximo, periodos, rangos, conteos)
Helpers/EstadisticasSolicitud.cs → cabecera de estadísticas (total, abiertas, tasa, media)
Helpers/Enlaces.cs → validación de los enlaces que se abren (solo http y https, sin credenciales embebidas)
Converters/Convertidores.cs, Converters/ColoresEstado.cs → enum → texto, null → Visibility, estado → color, interés → estrellas

ViewModels/Adjunto.cs → adjunto que pinta la vista (no es una entidad)
ViewModels/ColumnaItem.cs, ViewModels/ColumnasViewModel.cs → columna ocultable y su preferencia guardada
ViewModels/IDialogoService.cs → lo que el ViewModel le pide al usuario: avisos, confirmar, ficheros, enlaces
ViewModels/SolicitudEdicionViewModel.cs → búfer de la solicitud abierta: copia al abrir, valida y vuelca con AplicarA
ViewModels/EventoViewModel.cs → hito editable del búfer (fecha, tipo y descripción)
ViewModels/EmbudoViewModel.cs → periodos, límites y desplazamientos de la gráfica
ViewModels/GuardadoSolicitud.cs → validación, reapertura y persistencia del guardado
ViewModels/CambiosPendientes.cs → resolución de Guardar/Descartar/Cancelar
ViewModels/ExportacionCsv.cs → preferencias, destino y exportación del CSV
ViewModels/AdjuntosSolicitud.cs → carga, sustitución, borrado y apertura de documentos
ViewModels/CopiaSeguridad.cs → diálogo, destino y copia completa de la base
ViewModels/MainViewModel.cs → coordinación de filtros, selección, navegación, bindings y comandos
                               (sin WPF: delega acciones en servicios y habla con IDialogoService)

Views/DialogoService.cs → implementación WPF de IDialogoService (la silenciosa vive en los tests, como valor por defecto de MainViewModelDePrueba)
App.xaml, App.xaml.cs → tema, estilos compartidos, arranque, cultura y preferencias
Views/MainWindow.xaml(.cs) → lista maestra + panel de detalle + gráfica + bandeja
Views/CabeceraMetricas.xaml(.cs) → cabecera de métricas
Views/PestanaOferta.xaml(.cs), Views/PestanaSeguimiento.xaml(.cs), Views/PestanaAdjuntos.xaml(.cs) → pestañas del detalle
Views/FilaAdjunto.xaml(.cs) → fila de un adjunto (CV o carta): etiqueta, nombre y botones
Views/VentanaRequisitos.xaml(.cs) → ventana de lectura de los requisitos
Views/VentanaSeparadorCsv.xaml(.cs) → ventana modal para elegir el separador del CSV
Views/VisorAdjuntoWindow.xaml(.cs) → visor de PDF/DOCX/ODT sin abrir el programa externo
Resources/appicon.ico → icono de la ventana, del ejecutable y de la bandeja
Properties/PublishProfiles/PublicacionExeUnico.pubxml → publicación Release autocontenida de win-x64 como un único exe
GestorSolicitudes.Tests/ → xUnit: modelo, helpers, infraestructura, localización, contexto SQLite, estilos de las ventanas
                           y lógica del ViewModel; carpetas Models/, Data/, Helpers/, Infrastructure/, ViewModels/,
                           Views/, Core/, Architecture/ y Support/
02-DOCS/ → decisiones de diseño
.opencode/skills/ → skills del repo: tests-obligatorios, sonarcloud-gate y graphify
```

## Modelo de amenaza

Aplicación local de un solo usuario: no hay servidor ni red. La frontera de confianza es la cuenta de
Windows que la ejecuta.

- **Dónde viven los datos.** La base (`solicitudes.db`, con los documentos en BLOB), el registro de
  errores y las preferencias están en `%APPDATA%\GestorSolicitudes`, con las ACL que hereda el perfil;
  no se endurecen. Ese directorio es *Roaming*: con un perfil móvil, el CV y la carta se replican al
  servidor de perfiles y salen del equipo. Si eso importa, no uses perfil móvil; mover los datos a
  `%LOCALAPPDATA%` queda fuera de alcance.
- **El registro no es para compartir.** `errores.log` incluye rutas absolutas y, en los fallos de EF,
  el SQL. Revisa lo que envías antes de pegarlo en un informe.
- **Temporales.** Abrir un documento deja una copia sin cifrar en `%TEMP%\GestorSolicitudes\adjuntos`
  mientras el visor la usa; se borra al cerrar y al arrancar. Una segunda copia de la app no borra la
  carpeta de la primera.
- **Lo que sí se mitiga.** Los documentos se limitan a 2 MB al adjuntar, al migrar y al abrir; la
  migración solo lee y borra ficheros dentro de la carpeta `adjuntos`; el visor no vuelca tipos
  desconocidos; el CSV neutraliza fórmulas; los enlaces solo se abren si son `http`/`https` sin
  credenciales y al shell se le pasa la forma canónica.
- **Fuera del modelo.** Un enlace o unión de directorio dentro de `adjuntos`: `EstaDentro` compara
  rutas como texto. También quedan fuera un proceso del mismo usuario, las ACL explícitas y el
  endurecimiento del CI.

## Decisiones que conviene conocer antes de tocarlo

**Un solo `DbContext` durante toda la sesión.** Es una app monousuario, así que se aprovecha el
change tracking de EF: el panel de detalle edita un búfer y *Guardar* lo vuelca sobre la entidad que
ya está en seguimiento, con un `SaveChanges()` limpio. *Cancelar* descarta el búfer, desengancha
todo el `ChangeTracker` y recarga de disco. Si algún día esto se convierte en multiusuario o
multiventana, el patrón correcto pasa a ser un contexto por operación con `IDbContextFactory`.

**Los documentos viven en la base de datos.** `DocumentosSolicitud` guarda el CV y la carta como
BLOB, en una fila por candidatura y sin navegación desde `Solicitud`; `Solicitud` solo conserva el
nombre original. La interfaz muestra el nombre y activa el botón a partir de `AdjuntoCv` y
`AdjuntoCarta` del editor, sin cargar los bytes. La fila se lee solo al abrir el documento y el
contenido pendiente vive en el editor hasta que *Guardar* lo escribe. El límite de 2 MB mantiene la
base y sus copias manejables; `MigradorAdjuntos` pasa al arranque los ficheros de versiones anteriores
y el visor trabaja sobre una copia temporal que se borra al cerrar.

**La edición va por un búfer, no por la entidad.** `SolicitudEdicionViewModel` (`Editor`) copia los
datos al abrir y los valida mientras se escriben. La entidad no cambia hasta *Guardar*; *Cancelar*
descarta el búfer. La validación se realiza antes de aplicar los datos al modelo. Las filas de la tabla
siguen siendo entidades POCO de solo lectura y la lista se recarga después de cada guardado.

El historial sigue el mismo camino: los hitos editables viven como `EventoViewModel` en
`SolicitudEdicionViewModel.EventosEdicion`. Se emparejan con su entidad mediante `Original`, nunca
por posición ni por `Id`; al guardar se crean los nuevos, se actualizan los existentes y se eliminan
los quitados. Las bajas se conservan en el búfer hasta guardar, así que cancelar no las aplica.
`Solicitud.Eventos` es un `IReadOnlyList<Evento>` sobre un campo privado y se modifica mediante
`AgregarEvento` y `QuitarEvento`. `Evento` se crea con constructor y se actualiza con `Actualizar`;
EF accede a sus propiedades por campo (`UsePropertyAccessMode(Field)`).

**El modelo está encapsulado.** `Solicitud` se crea con empresa y puesto; su constructor sin
parámetros es privado para EF. Los setters de sus propiedades son privados y los cambios pasan por
métodos de negocio (`ActualizarOferta`, `ActualizarCondiciones`, `CambiarEstado`, entre otros), que
aplican las validaciones y longitudes admitidas. `Solicitud.CrearCopia()` centraliza la duplicación de
la parte reutilizable de una oferta. El historial de las refactorizaciones está en git; las decisiones de diseño, en `02-DOCS/decisiones/`.

**Estados y reapertura.** Una candidatura cerrada solo vuelve a abrirse con `Solicitud.Reabrir`,
nunca por el combo de estado. `CambiarEstado` rechaza el paso de cerrado a abierto, exige un motivo
válido en los tres cierres negativos, lo limpia en el resto y fija hoy como fecha de cierre si
falta. No se añaden estados nuevos: «Reabierta» es una acción, no un estado. Desde cualquier estado
abierto se puede pasar a *Oferta aceptada* u *Oferta rechazada por mí*; una oferta ya cerrada se
acepta reabriéndola antes a *Oferta recibida*. En cambio, una oferta aceptada sí puede pasar a *Descartado*,
*Retirada* u *Oferta rechazada por mí* como corrección; el porqué se anota en las notas. Las tablas de transiciones y las decisiones están en
[`02-DOCS/decisiones/estados-y-reapertura.md`](02-DOCS/decisiones/estados-y-reapertura.md).

**El motivo de cierre sigue llamándose `MotivoRechazo`.** El enum y la propiedad no se renombraron
aunque ahora sirvan también a *Retirada por mí* y *Oferta rechazada por mí*; cambiarlo a
`MotivoCierre` queda para otra refactorización.

**`RespuestaEmpresa` y `Notas` son texto libre sin límite.** El resto de campos de texto tiene una
constante `LongitudMaximaX` que comparten `[MaxLength]` y la validación del modelo.

**Los hitos que crea el modelo están en castellano.** `Reapertura`, `Respuesta` y `Rechazo` guardan
su descripción en castellano aunque la interfaz esté en inglés o alemán: el modelo no puede usar
`Localizacion` (lo prohíbe la regla de capas), así que solo se traduce el tipo del hito. El prefijo
del hito de reapertura es una constante compartida con la franja de *Seguimiento*. Queda pendiente
otra refactorización: guardar valores únicos y traducirlos al mostrarlos.

**Ningún modelo expone setters públicos.** Un test por reflexión lo vigila; `Solicitud` y `Evento`
solo cambian mediante métodos de negocio y EF escribe por campo.

**`EnsureCreated()` en lugar de migraciones.** Va bien para empezar, pero no versiona el esquema:
si añades una propiedad nueva al modelo, la tabla existente no se actualiza sola. Cuando quieras
evolucionarlo sin borrar datos:

```bash
dotnet tool install --global dotnet-ef
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet ef migrations add Inicial
dotnet ef database update
```

y cambia `EnsureCreated()` por `db.Database.Migrate()` en `App.xaml.cs`.

**Las fechas salen de un solo reloj.** Todo «hoy» de la aplicación sale de `Reloj`
(`Infrastructure`), que envuelve `System.TimeProvider`; `Solicitud` recibe su proveedor en el
constructor, los ViewModels un `Reloj` opcional y los helpers la fecha por parámetro. Las fechas se
guardan con `DateTimeKind.Unspecified`, que es lo que esperan SQLite y el `DatePicker`. Solo
`RegistroErrores` usa la hora local del sistema, porque la marca del log no es una fecha de negocio.
Las decisiones y los límites están en
[`02-DOCS/decisiones/reloj-y-fechas.md`](02-DOCS/decisiones/reloj-y-fechas.md).

**Los diálogos pasan por `IDialogoService`.** El ViewModel no toca WPF: pide avisos,
confirmaciones, elegir fichero y abrir enlaces a la interfaz (`IDialogoService`, en `ViewModels`),
que implementa `DialogoService` en `.Views` con `MessageBox` y los diálogos de WPF. Los tests
inyectan un falso y así se prueban comandos que antes quedaban fuera por
`[ExcludeFromCodeCoverage]` (`Guardar` inválido, `Eliminar`, `ExportarCsv`, `Adjuntar`,
`AbrirEnlace`). Un test de fuentes vigila que ningún ViewModel vuelva a llamar a `MessageBox`,
`OpenFileDialog`, `SaveFileDialog` ni `Process.Start`.

**Estilo guiado por StyleCop.** El analizador `StyleCop.Analyzers` corre sobre la app con un juego
mínimo de reglas activas (ver `.editorconfig` y `stylecop.json`): nada de documentación XML
obligatoria ni cabeceras de copyright. Además están activos `IDE0005` (usings sobrantes), `IDE0161`
(namespace de fichero) y `SA1101` (`this.`), y `Directory.Build.props` trata los avisos como errores.
`dotnet format` deja el código formateado y `dotnet format --verify-no-changes` verifica que no haya
nada pendiente.

## Ideas para seguir

- Recordatorios incluso cuando la app está cerrada del todo (arrancar un proceso en segundo plano con Windows)
- Migrar a Avalonia si algún día quieres ejecutarlo también en macOS o Linux
