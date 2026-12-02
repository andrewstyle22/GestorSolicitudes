# Plan de refactor del reloj y las fechas

Sonar marca S6562 («Always set the "DateTimeKind" when creating new "DateTime" instances») y el proyecto reparte `DateTime.Today` por modelos, helpers y ViewModels. Este plan centraliza la lectura del día en un `Reloj` que envuelve `System.TimeProvider`, inyecta el proveedor en `Solicitud` y deja una regla de fuentes que impide volver a crear fechas sueltas.

No se migra a `DateOnly`: SQLite guarda `DateTime` como TEXT y el `DatePicker` de WPF trabaja con `DateTime`. Tampoco se cambia el esquema ni los datos existentes.

---

## 1. Decisiones tomadas

| # | Tema | Decisión |
|---|------|----------|
| 1 | Reloj | `Infrastructure/Reloj.cs`: clase `sealed`, constructor opcional con `System.TimeProvider` y propiedades `Proveedor` y `Hoy`. `Hoy` devuelve la fecha local sin hora y con `DateTimeKind.Unspecified`, que es lo que guarda SQLite y lo que entrega el `DatePicker`. |
| 2 | Entidad | `Solicitud` recibe un `TimeProvider?` opcional en el constructor, guardado en un campo no mapeado por EF. `DiasDesdeSolicitud`, `DiasProceso` y `SeguimientoPendiente` siguen siendo propiedades para no tocar los bindings XAML. `SeguimientoPendienteEn(DateTime hoy)` permite a los helpers usar la fecha del reloj de la aplicación. |
| 3 | ViewModels | `MainViewModel`, `SolicitudEdicionViewModel` y `EventoViewModel` reciben un `Reloj?` opcional (último parámetro). `App` inyecta `new Reloj()`. Los constructores sin reloj siguen funcionando y usan `TimeProvider.System`. |
| 4 | Helpers | `EmbudoHelper.Calcular` y `CalcularPeriodos` reciben `DateTime hoy`; `EstadisticasSolicitud.Calcular` recibe `DateTime hoy` y usa `SeguimientoPendienteEn`. Los helpers no dependen de `Infrastructure`. |
| 5 | Registro | `RegistroErrores` conserva `DateTime.Now`: la marca del log es la hora local del sistema, no una fecha de negocio. Queda como excepción documentada de la regla de fuentes. |
| 6 | Tipo de fecha | Se mantiene `DateTime` con `DateTimeKind.Unspecified`. No se usa `DateOnly` ni se migra la base. |
| 7 | Tests | `RelojFijo` (un `TimeProvider` con fecha fija, construido con año/mes/día y con `Hoy` para las aserciones) se usa solo en los tests nuevos o en los que toquen el reloj. El resto sigue con `DateTime.Today` y pasa porque el constructor sin reloj usa el sistema. |
| 8 | Vigilancia | `FuentesTests` prohíbe `DateTime.Today`, `DateTime.Now`, `DateTime.UtcNow` y `new DateTime(...)` sin `DateTimeKind` fuera de `Reloj.cs` y `RegistroErrores.cs`. |

La decisión 2 es la que evita romper la regla de arquitectura: `Models` no puede depender de `Helpers` ni de `Infrastructure`, pero sí de un tipo de `System` como `TimeProvider`.

---

## 2. Reglas de cada commit

1. `dotnet test` en verde (los avisos son errores), incluidos `ArquitecturaTests` y `FuentesTests`.
2. `dotnet format GestorSolicitudes.slnx --verify-no-changes`.
3. Antes de cambiar una firma, buscar todos sus llamadores con `grep`; se actualizan producción y tests en el mismo commit.
4. `sonarcloud-gate` local antes de commitear.
5. Mensaje en español; un commit, una idea reversible. El push lo hace el autor; el agente no hace push.
6. Al terminar cada paso se actualiza `CONTEXT.md` en el mismo commit.

Tamaño estimado: **S** (<20 ficheros tocados), **M** (más).

---

## 3. Commits y prompts

### Etapa T0. Preparación

| # | Commit | Tam. |
|---|--------|------|
| T0.1 | `docs: plan de refactor del reloj` | S |

Se hace copiando este plan a `02-DOCS/` y sustituyendo `CONTEXT.md` por la versión que lo acompaña: etapas T0–T6, siguiente paso T1.1 y el pendiente de `DateTime.Today` retirado de «Fuera del plan».

### Etapa T1. El reloj

| # | Commit | Tam. |
|---|--------|------|
| T1.1 | `feat: añadir el reloj centralizado` | S |

```
Lee CONTEXT.md y haz solo este commit. No cambies ningún consumidor todavía.

1. Crea Infrastructure/Reloj.cs:
   - public sealed class Reloj.
   - Constructor Reloj(TimeProvider? proveedor = null) que guarda proveedor ?? TimeProvider.System.
   - public TimeProvider Proveedor => this.proveedor.
   - public DateTime Hoy => DateTime.SpecifyKind(this.proveedor.GetLocalNow().Date,
     DateTimeKind.Unspecified).
   - Comentario breve: es el único punto de lectura del día; Unspecified encaja con SQLite
     y con el DatePicker.
2. Crea GestorSolicitudes.Tests/Support/RelojFijo.cs: un TimeProvider con una fecha fija,
   GetUtcNow con ese instante, LocalTimeZone = TimeZoneInfo.Utc y una propiedad Hoy para
   las aserciones. El constructor recibe año, mes y día (new DateTime(..., DateTimeKind.Unspecified)
   dentro del propio tipo) para no reintroducir S6562 en los tests.
3. Crea GestorSolicitudes.Tests/Infrastructure/RelojTests.cs:
   - Hoy devuelve la fecha del proveedor sin hora y con DateTimeKind.Unspecified.
   - Sin proveedor, Proveedor es TimeProvider.System.
4. ArquitecturaTests: añade "Reloj" al array de LaInfraestructuraContieneSusNueveTipos y
   renombra el test a LaInfraestructuraContieneSusTipos (sigue comprobando todos los tipos).
5. No toques Solicitud, ViewModels ni Helpers.

Mensaje del commit: feat: añadir el reloj centralizado
Reglas: dotnet test y dotnet format --verify-no-changes en verde, sonarcloud-gate local,
actualiza CONTEXT.md en el mismo commit y no hagas push.
```

### Etapa T2. La entidad

| # | Commit | Tam. |
|---|--------|------|
| T2.1 | `refactor: inyectar el reloj en Solicitud` | M |

```
Lee CONTEXT.md y haz solo este commit.

1. Solicitud:
   - Añade private readonly TimeProvider reloj.
   - El constructor privado de EF asigna TimeProvider.System.
   - El constructor público pasa a Solicitud(string empresa, string puesto,
     TimeProvider? reloj = null): asigna this.reloj = reloj ?? TimeProvider.System y
     this.FechaSolicitud = this.Hoy.
   - Quita el inicializador = DateTime.Today de FechaSolicitud.
   - Añade private DateTime Hoy => DateTime.SpecifyKind(this.reloj.GetLocalNow().Date,
     DateTimeKind.Unspecified).
   - Sustituye DateTime.Today por this.Hoy en ExigirFechasPosteriores, CambiarEstado,
     Reabrir, DiasDesdeSolicitud, DiasProceso y SeguimientoPendiente.
   - Añade public bool SeguimientoPendienteEn(DateTime hoy) con la condición actual y haz
     que la propiedad SeguimientoPendiente delegue en él con this.Hoy.
   - CrearCopia pasa this.reloj al nuevo Solicitud.
2. SolicitudBuilder: constructor opcional TimeProvider? reloj = null; guarda el proveedor,
   crea el campo solicitud con él y pásalo también en Construir.
3. Tests:
   - RelojFijo ya existe en Support/.
   - Añade a SolicitudTests un test con RelojFijo que compruebe DiasDesdeSolicitud,
     SeguimientoPendiente, CambiarEstado (FechaCierre y hito Rechazo) y Reabrir.
   - No reescribas los tests existentes: sin reloj se usa TimeProvider.System y siguen
     comparando contra DateTime.Today.
4. Comprueba que EF no mapea el campo reloj: deben pasar AppDbContextTests y
   VerificarColumnas_CubreTodasLasColumnasDelModelo.

Mensaje del commit: refactor: inyectar el reloj en Solicitud
Reglas: dotnet test y dotnet format --verify-no-changes en verde, sonarcloud-gate local,
actualiza CONTEXT.md en el mismo commit y no hagas push.
```

### Etapa T3. Los helpers

| # | Commit | Tam. |
|---|--------|------|
| T3.1 | `refactor: pasar la fecha a los helpers` | M |

```
Lee CONTEXT.md y haz solo este commit.

1. EmbudoHelper.Calcular(..., CultureInfo cultura, DateTime hoy) y
   CalcularPeriodos(GranularidadEmbudo granularidad, int desplazamiento, DateTime hoy):
   sustituye DateTime.Today por hoy. Mantén el new DateTime(..., DateTimeKind.Unspecified)
   de InicioDePeriodo.
2. EstadisticasSolicitud.Calcular(IReadOnlyList<Solicitud> solicitudes, DateTime hoy):
   cuenta los seguimientos pendientes con s.SeguimientoPendienteEn(hoy).
3. Actualiza los llamadores de producción (MainViewModel) pasando DateTime.Today de momento;
   en el siguiente commit será this.reloj.Hoy. No añadas el reloj todavía.
4. Actualiza EmbudoHelperTests, EstadisticasSolicitudTests y ViewModelEmbudoTests con
   DateTime.Today (o una fecha fija) en las llamadas.

Mensaje del commit: refactor: pasar la fecha a los helpers
Reglas: dotnet test y dotnet format --verify-no-changes en verde, sonarcloud-gate local,
actualiza CONTEXT.md en el mismo commit y no hagas push.
```

### Etapa T4. Los ViewModels

| # | Commit | Tam. |
|---|--------|------|
| T4.1 | `refactor: usar el reloj en los ViewModels` | M |

```
Lee CONTEXT.md y haz solo este commit.

1. MainViewModel:
   - Constructor con Reloj? reloj = null como último parámetro; campo readonly Reloj reloj
     con reloj ?? new Reloj().
   - Inicializa fechaDesde y fechaHasta con this.reloj.Hoy antes de Recargar.
   - Sustituye DateTime.Today por this.reloj.Hoy en LimpiarFechas, DesdeHoy, HastaHoy,
     SeguimientosVencidosAhora, AnadirEvento y el nombre del CSV.
   - Pasa this.reloj.Hoy a EmbudoHelper.Calcular, CalcularPeriodos y
     EstadisticasSolicitud.Calcular.
   - En el filtro SoloConSeguimientoPendiente usa s.SeguimientoPendienteEn(this.reloj.Hoy).
   - Pasa this.reloj.Proveedor a new Solicitud en Nueva; this.reloj a
     new SolicitudEdicionViewModel en Abrir; this.reloj a new EventoViewModel en AnadirEvento.
2. SolicitudEdicionViewModel: constructor con Reloj? reloj = null; campo; inicializa
   fechaSolicitud y fechaSolicitudAnterior con this.reloj.Hoy; crea los EventoViewModel con
   new EventoViewModel(this.reloj).
3. EventoViewModel: constructor con Reloj? reloj = null que asigna
   fecha = (reloj ?? new Reloj()).Hoy; quita el inicializador DateTime.Today.
4. App.xaml.cs: pasa reloj: new Reloj() a MainViewModel.
5. Tests: los constructores siguen siendo compatibles. Añade un test con RelojFijo en
   ViewModelTests (Nueva y AnadirEvento usan la fecha fija) y otro en SolicitudEdicionTests
   (la fecha por defecto del editor). No reescribas los 157 new MainViewModel.

Mensaje del commit: refactor: usar el reloj en los ViewModels
Reglas: dotnet test y dotnet format --verify-no-changes en verde, sonarcloud-gate local,
actualiza CONTEXT.md en el mismo commit y no hagas push.
```

### Etapa T5. Vigilancia

| # | Commit | Tam. |
|---|--------|------|
| T5.1 | `test: prohibir fechas sin reloj fuera de Reloj` | S |

```
Lee CONTEXT.md y haz solo este commit.

1. FuentesTests: añade LasFechasSeCreanConElReloj:
   - Recorre FicherosDeCodigo().
   - Excluye Reloj.cs y RegistroErrores.cs.
   - Assert.DoesNotContain de DateTime.Today, DateTime.Now y DateTime.UtcNow.
   - Busca new DateTime(...) y exige DateTimeKind en la misma coincidencia.
   - Canario: FicherosDeCodigo() incluye Reloj.cs.
   Documenta el límite: la regla es textual; no ve constructores partidos en varias líneas
   ni distingue comentarios o cadenas.
2. Añade el comentario de excepción en RegistroErrores.Entrada: la marca del log es la hora
   local del sistema y se queda con DateTime.Now a propósito.
3. Pasa dotnet test; corrige cualquier DateTime.Today que quede en producción.

Mensaje del commit: test: prohibir fechas sin reloj fuera de Reloj
Reglas: dotnet test y dotnet format --verify-no-changes en verde, sonarcloud-gate local,
actualiza CONTEXT.md en el mismo commit y no hagas push.
```

### Etapa T6. Cierre

| # | Commit | Tam. |
|---|--------|------|
| T6.1 | `docs: documentar el reloj y las fechas` | S |
| T6.2 | `chore: actualizar el grafo y pasada final de sonarcloud-gate` | S |

```
Lee CONTEXT.md y haz solo este commit de documentación, sin tocar código.

1. README.md: añade un apartado «Fechas y reloj»: todo «hoy» sale de Reloj; Solicitud recibe
   un TimeProvider; las fechas se guardan con DateTimeKind.Unspecified; RegistroErrores es
   la excepción.
2. AGENTS.md: añade la convención: no uses DateTime.Today/Now en producción; el día sale de
   Reloj o de la fecha que recibe el helper; Solicitud recibe su TimeProvider.
3. Crea 02-DOCS/decisiones/reloj-y-fechas.md con las decisiones de la sección 1 y los límites
   conocidos (entidades cargadas de la base usan TimeProvider.System; DateOnly fuera de
   alcance; tests existentes con DateTime.Today).
4. CONTEXT.md: marca T1–T6, anota las decisiones y retira el pendiente de DateTime.Today.
5. Haz grep de DateTime.Today/Now en README, AGENTS, 02-DOCS y .opencode, y corrige lo que
   contradiga este plan.

Mensaje del commit: docs: documentar el reloj y las fechas
Reglas: actualiza CONTEXT.md en el mismo commit y no hagas push.
```

T6.2: ejecutar `graphify update .` a mano, `sonarcloud-gate` y revisar el gate en el PR.

---

## 4. Pruebas manuales

Al terminar T4.1, arrancar la aplicación en Windows:

1. Crear una candidatura: la fecha de solicitud debe ser hoy.
2. Añadir un evento: debe nacer con la fecha de hoy.
3. Cerrarla como «Descartado»: la fecha de cierre debe ser hoy y el hito de rechazo también.
4. Reabrirla: la fecha de reapertura debe ser hoy y el seguimiento propuesto, hoy + 7.
5. Exportar un CSV: el nombre debe llevar la fecha de hoy.
6. Abrir una base existente: las fechas guardadas no cambian y los filtros de seguimiento
   siguen respondiendo igual.
7. Provocar un error controlado y comprobar que `errores.log` sigue escribiendo la hora local.

---

## 5. Riesgos

| Riesgo | Cuándo | Mitigación |
|--------|--------|------------|
| EF intenta mapear el campo `reloj` | T2.1 | Es un campo, no una propiedad; lo vigilan `AppDbContextTests` y `VerificarColumnas_CubreTodasLasColumnasDelModelo`. |
| `Unspecified` y `Local` se comparan distinto | T2.1–T4.1 | `DateTime` compara por ticks, no por `Kind`; los tests que siguen usando `DateTime.Today` lo demuestran. |
| Las entidades cargadas de la base usan `TimeProvider.System`, no el reloj inyectado | T4.1 | En producción ambos son el sistema; para tests deterministas se construyen con `RelojFijo`. Los helpers usan `SeguimientoPendienteEn(hoy)`. |
| Cambiar la firma de `EmbudoHelper` o `EstadisticasSolicitud` deja llamadores sin actualizar | T3.1 | `grep` de cada método antes del cambio; producción y tests en el mismo commit. |
| El nuevo parámetro de `MainViewModel` rompe llamadas posicionales | T4.1 | Va al final y es opcional; los 157 `new MainViewModel` siguen compilando. |
| La regla de `FuentesTests` da falsos positivos o negativos | T5.1 | Es textual y simple; se documenta su límite. Un comentario con `DateTime.Today` también falla: se reescribe. |
| `RegistroErrores` se queda con `DateTime.Now` | T5.1 | Es una excepción deliberada y documentada; S6562 no marca `DateTime.Now`, solo los constructores sin `Kind`. |
| S6562 sigue recomendando `DateOnly` | T6.2 | La regla se satisface con `DateTimeKind.Unspecified`; migrar a `DateOnly` es otro cambio, con esquema y bindings. |

---

## 6. Fuera de este plan

- Migrar las fechas a `DateOnly`.
- Inyectar el `TimeProvider` en las entidades que carga EF (interceptor de materialización).
- Reescribir todos los tests para que usen un reloj fijo.
- Cambiar el formato de fecha del CSV o de la interfaz.
- Introducir un contenedor de inyección de dependencias.
