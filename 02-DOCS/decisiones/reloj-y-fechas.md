# El reloj y las fechas

Todas las fechas de negocio salen de un único punto: `Reloj` (`Infrastructure`), que envuelve
`System.TimeProvider`. Así los tests pueden fijar el día con `RelojFijo` y Sonar deja de marcar
S6562. No se migra a `DateOnly`: SQLite guarda `DateTime` como TEXT y el `DatePicker` de WPF
trabaja con `DateTime`.

## Decisiones

- **`Reloj.Hoy`** devuelve la fecha local sin hora y con `DateTimeKind.Unspecified`, que es lo que
  guarda SQLite y lo que entrega el `DatePicker`.
- **`Solicitud` recibe un `TimeProvider?` opcional** en el constructor, guardado en un campo no
  mapeado por EF; el constructor privado de EF usa el del sistema. `DiasDesdeSolicitud`,
  `DiasProceso` y `SeguimientoPendiente` siguen siendo propiedades para no tocar los bindings.
  `SeguimientoPendienteEn(DateTime hoy)` permite a los helpers usar la fecha del reloj sin
  depender de `Infrastructure`.
- **Los ViewModels reciben un `Reloj?` opcional al final** (`MainViewModel`,
  `SolicitudEdicionViewModel` y `EventoViewModel`). `App` inyecta `new Reloj()`; los constructores
  sin reloj usan `TimeProvider.System`, así que las llamadas existentes siguen compilando.
- **Los helpers reciben la fecha explícita.** `EmbudoHelper.Calcular`, `CalcularPeriodos` y
  `EstadisticasSolicitud.Calcular` reciben `DateTime hoy`: una utilidad pura no lee el reloj.
- **`RegistroErrores` conserva `DateTime.Now`.** La marca del log es la hora local del sistema, no
  una fecha de negocio. S6562 no marca `DateTime.Now`, solo los constructores sin `DateTimeKind`.
- **La regla se vigila.** `FuentesTests` prohíbe `DateTime.Today`, `DateTime.Now`, `DateTime.UtcNow`
  y `new DateTime(...)` sin `DateTimeKind` fuera de `Reloj.cs` y `RegistroErrores.cs`. Es textual y
  simple: también falla un comentario con `DateTime.Today`, y se reescribe.

## Límites conocidos

- Las entidades cargadas de la base usan `TimeProvider.System`, no el reloj inyectado. En
  producción ambos son el sistema; para tests deterministas se construyen con `RelojFijo` y los
  helpers usan `SeguimientoPendienteEn(hoy)`.
- Migrar a `DateOnly` queda fuera: cambiaría esquema y bindings.
- Los tests existentes que no tocan el reloj siguen usando `DateTime.Today` y pasan porque el
  constructor sin reloj usa el sistema. Reescribirlos todos no aporta y queda fuera.
- Inyectar el proveedor en las entidades que materializa EF exigiría un interceptor; no se hace.
