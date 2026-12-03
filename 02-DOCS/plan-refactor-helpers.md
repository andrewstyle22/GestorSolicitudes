# Plan de reorganización de Helpers

`Helpers/` tiene 18 ficheros que mezclan utilidades puras con infraestructura (acceso a disco, procesos, preferencias del usuario, registro de errores). Este plan separa la infraestructura en una **capa plana nueva, `Infrastructure`**, con su propia regla en `ArquitecturaTests`, y deja en `Helpers` solo las utilidades puras.

Se mantiene el criterio de la reorganización anterior: una carpeta por capa, **un solo nivel de namespace** (`GestorSolicitudes.Infrastructure`, sin subcarpetas con namespace propio, porque `ArquitecturaTests` solo reconoce un nivel) y carpetas y namespaces coincidentes (IDE0130 está activo como aviso en producción).

A diferencia de la reorganización anterior, **aquí sí cambian los namespaces** de los ficheros que se mueven: cada commit actualiza los `using` de sus consumidores.

---

## 1. Decisiones tomadas

| # | Tema | Decisión |
|---|------|----------|
| 1 | Capa nueva | `Infrastructure`: carpeta `Infrastructure/` y namespace `GestorSolicitudes.Infrastructure`, plana. |
| 2 | Qué pasa a `Infrastructure` (9 ficheros) | `InstanciaUnica`, `RegistroErrores`, `PreferenciaCsv`, `PreferenciaIdioma`, `AdjuntosHelper`, `DocumentoDemasiadoGrandeException`, `DocumentoHelper`, `LectorAdjuntos` y `TemporalesAdjuntos`. |
| 3 | Qué se queda en `Helpers` (9 ficheros) | `ColumnasHelper`, `CsvExportador`, `EmbudoHelper`, `Enlaces`, `EnumHelper`, `EstadisticasSolicitud`, `Paginador`, `TextoHelper` y `Traducciones` (con el enum `Idioma`). |
| 4 | Dirección de las dependencias | `Infrastructure` puede depender de `Models` y de `Helpers`. `Models`, `Helpers` y `Data` **no** pueden depender de `Infrastructure`. `Infrastructure` no puede depender de `Data`, `Converters`, `ViewModels` ni `Views`. El Núcleo, `ViewModels` y `Views` pueden usarla. |
| 5 | Tests | Los de la capa nueva van a `GestorSolicitudes.Tests/Infrastructure/`. Para evitar el choque de nombres, la carpeta de tests que hoy se llama `Infrastructure/` (soporte de tests) se divide: `Support/` (`DialogoFalso`, `TestDb`, `ViewModelTestExtensions`) y `Architecture/` (`ArquitecturaTests`). Los tests mantienen el namespace `GestorSolicitudes.Tests`. |
| 6 | Orden | La regla de arquitectura se escribe antes de mover nada. La capa no puede quedar vacía: un test canario lo comprueba al terminar. |

Las decisiones 2 y 5 son propuestas de este plan: confirmarlas antes de empezar.

---

## 2. Reglas de cada commit

1. `dotnet test` en verde (los avisos son errores), incluidos `ArquitecturaTests` y `FuentesTests`.
2. `dotnet format GestorSolicitudes.slnx --verify-no-changes`.
3. Mover con `git mv`. En los commits de mover, solo cambian la ruta, el `namespace` de los ficheros movidos y los `using` de quien los usa.
4. Antes de mover un fichero, comprobar con `grep` sus dependencias reales. Si depende de `Data`, `Converters`, `ViewModels` o `Views`, parar y avisar.
5. `sonarcloud-gate` local antes de commitear.
6. Mensaje en español; un commit, una idea reversible. El push lo hace el autor; el agente no hace push.
7. Al terminar cada paso se actualiza `CONTEXT.md` en el mismo commit.

Tamaño estimado: **S** (<20 ficheros tocados), **M** (más).

---

## 3. Commits y prompts

### Etapa H0. Preparación

| # | Commit | Tam. |
|---|--------|------|
| H0.1 | `docs: plan de la reorganización de Helpers` | S |

Se hace copiando este plan a `02-DOCS/` y sustituyendo `CONTEXT.md` por la versión que lo acompaña. No hace falta prompt.

### Etapa H1. Regla de arquitectura

| # | Commit | Tam. |
|---|--------|------|
| H1.1 | `test: regla de arquitectura de la capa Infrastructure` | S |

```
Lee CONTEXT.md y haz solo este commit. No muevas ningún fichero de producción.

1. ArquitecturaTests: lee primero cómo se definen las capas (EnNamespace con un solo nivel) y
   añade la capa Infrastructure (GestorSolicitudes.Infrastructure). Añade las reglas:
   - Models, Helpers y Data no dependen de Infrastructure.
   - Infrastructure no depende de Data, Converters, ViewModels ni Views (sí puede depender de
     Models y de Helpers).
   Sigue el estilo de las reglas existentes y no debilites ninguna.
2. FuentesTests: añade Infrastructure a las carpetas de capa que enumera FicherosDeCodigo()
   (con TopDirectoryOnly y tolerando que la carpeta aún no exista).
3. Hoy la capa está vacía, así que las reglas pasan sin comprobar nada: déjalo anotado con un
   comentario que remita al test canario del paso H3.1.

Mensaje del commit: test: regla de arquitectura de la capa Infrastructure
Reglas: dotnet test y dotnet format --verify-no-changes en verde, sonarcloud-gate local,
actualiza CONTEXT.md en el mismo commit y no hagas push.
```

### Etapa H2. Mover los ficheros

| # | Commit | Tam. |
|---|--------|------|
| H2.1 | `refactor: mover RegistroErrores e InstanciaUnica a Infrastructure` | S |
| H2.2 | `refactor: mover PreferenciaCsv y PreferenciaIdioma a Infrastructure` | S |
| H2.3 | `refactor: mover los ficheros de adjuntos a Infrastructure` | M |

```
Lee CONTEXT.md y haz solo este commit.

1. Con git mv, mueve a Infrastructure/ (carpeta nueva en la raíz): RegistroErrores.cs e
   InstanciaUnica.cs.
2. Cambia su namespace a GestorSolicitudes.Infrastructure.
3. Actualiza los using de todos los que los usan (producción y tests), añadiendo
   using GestorSolicitudes.Infrastructure; donde haga falta y quitando
   using GestorSolicitudes.Helpers; solo si ya no se usa nada de Helpers en ese fichero.
4. Antes de mover, comprueba con grep que no dependen de Data, Converters, ViewModels ni Views.
   Si dependen, para y avísame.
5. Los tests (RegistroErroresTests e InstanciaUnicaTests) NO se mueven todavía; solo se
   actualizan sus using.

Mensaje del commit: refactor: mover RegistroErrores e InstanciaUnica a Infrastructure
Reglas: dotnet test y dotnet format --verify-no-changes en verde, sonarcloud-gate local,
actualiza CONTEXT.md en el mismo commit y no hagas push.
```

```
Lee CONTEXT.md y haz solo este commit.

1. Con git mv, mueve a Infrastructure/: PreferenciaCsv.cs y PreferenciaIdioma.cs.
2. Cambia su namespace a GestorSolicitudes.Infrastructure. PreferenciaIdioma usa el enum
   Idioma, que vive en Traducciones.cs (Helpers): añade using GestorSolicitudes.Helpers; donde
   haga falta; Infrastructure puede depender de Helpers.
3. Actualiza los using de todos los que los usan: Localizacion (Núcleo), ViewModels, Views y
   los tests.
4. Antes de mover, comprueba con grep que no dependen de Data, Converters, ViewModels ni Views.
   Si dependen, para y avísame.
5. Los tests (PreferenciaCsvTests y PreferenciaIdiomaTests) NO se mueven todavía.

Mensaje del commit: refactor: mover PreferenciaCsv y PreferenciaIdioma a Infrastructure
Reglas: dotnet test y dotnet format --verify-no-changes en verde, sonarcloud-gate local,
actualiza CONTEXT.md en el mismo commit y no hagas push.
```

```
Lee CONTEXT.md y haz solo este commit.

1. Con git mv, mueve a Infrastructure/: AdjuntosHelper.cs,
   DocumentoDemasiadoGrandeException.cs, DocumentoHelper.cs, LectorAdjuntos.cs y
   TemporalesAdjuntos.cs.
2. Cambia su namespace a GestorSolicitudes.Infrastructure y actualiza los using de todos los
   que los usan: el Núcleo (MigradorAdjuntos, App), MainViewModel, VisorAdjuntoWindow y los
   tests. Los cinco se mueven juntos porque se usan entre sí.
3. Antes de mover, comprueba con grep que no dependen de Data, Converters, ViewModels ni Views.
   Si dependen, para y avísame.
4. Los tests de estos ficheros NO se mueven todavía.

Mensaje del commit: refactor: mover los ficheros de adjuntos a Infrastructure
Reglas: dotnet test y dotnet format --verify-no-changes en verde, sonarcloud-gate local,
actualiza CONTEXT.md en el mismo commit y no hagas push.
```

### Etapa H3. Que la capa no quede vacía

| # | Commit | Tam. |
|---|--------|------|
| H3.1 | `test: la capa Infrastructure no puede quedar vacía` | S |

```
Lee CONTEXT.md y haz solo este commit.

1. ArquitecturaTests: añade un test canario que compruebe que la capa Infrastructure contiene
   los nueve tipos esperados (RegistroErrores, InstanciaUnica, PreferenciaCsv,
   PreferenciaIdioma, AdjuntosHelper, DocumentoDemasiadoGrandeException, DocumentoHelper,
   LectorAdjuntos y TemporalesAdjuntos), para que una mudanza futura no la deje vacía y las
   reglas pasen sin comprobar nada.
2. FuentesTests: añade un canario que compruebe que FicherosDeCodigo() incluye
   RegistroErrores.cs y LectorAdjuntos.cs.
3. Quita el comentario del paso H1.1 que avisaba de que la capa estaba vacía.

Mensaje del commit: test: la capa Infrastructure no puede quedar vacía
Reglas: dotnet test y dotnet format --verify-no-changes en verde, sonarcloud-gate local,
actualiza CONTEXT.md en el mismo commit y no hagas push.
```

### Etapa H4. Tests

Los tests mantienen el namespace `GestorSolicitudes.Tests`: solo cambian de carpeta.

| # | Commit | Tam. |
|---|--------|------|
| H4.1 | `refactor: dividir la carpeta de soporte de los tests` | S |
| H4.2 | `refactor: agrupar los tests de Infrastructure` | S |

```
Lee CONTEXT.md y haz solo este commit. Usa git mv dentro de GestorSolicitudes.Tests; no cambies
ningún namespace ni using.

La carpeta GestorSolicitudes.Tests/Infrastructure/ hoy contiene el soporte de los tests, y su
nombre chocará con los tests de la capa nueva. Divídela:
- Support/: DialogoFalso.cs, TestDb.cs, ViewModelTestExtensions.cs.
- Architecture/: ArquitecturaTests.cs.
Deja vacía y elimina la carpeta Infrastructure/ de los tests.

Mensaje del commit: refactor: dividir la carpeta de soporte de los tests
Reglas: dotnet test y dotnet format --verify-no-changes en verde, sonarcloud-gate local,
actualiza CONTEXT.md en el mismo commit y no hagas push.
```

```
Lee CONTEXT.md y haz solo este commit. Usa git mv dentro de GestorSolicitudes.Tests; no cambies
ningún namespace ni using.

Mueve a GestorSolicitudes.Tests/Infrastructure/ los tests de la capa nueva, que hoy están en
Helpers/: DocumentoHelperTests.cs, InstanciaUnicaTests.cs, LectorAdjuntosTests.cs,
PreferenciaCsvTests.cs, PreferenciaIdiomaTests.cs, RegistroErroresTests.cs y
TemporalesAdjuntosTests.cs. Si existe algún test de AdjuntosHelper o de
DocumentoDemasiadoGrandeException, muévelo también. MigradorAdjuntosTests se queda en Core/,
porque el migrador es del Núcleo.

Mensaje del commit: refactor: agrupar los tests de Infrastructure
Reglas: dotnet test y dotnet format --verify-no-changes en verde, sonarcloud-gate local,
actualiza CONTEXT.md en el mismo commit y no hagas push.
```

### Etapa H5. Cierre

| # | Commit | Tam. |
|---|--------|------|
| H5.1 | `docs: actualizar la estructura y documentar la capa Infrastructure` | S |
| H5.2 | `chore: actualizar el grafo y pasada final de sonarcloud-gate` | S |

```
Lee CONTEXT.md y haz solo este commit de documentación, sin tocar código.

1. README.md, sección «Estructura»: describe la capa Infrastructure (nueve ficheros) y deja
   Helpers con las nueve utilidades puras; actualiza las rutas de los ficheros que se citen.
2. AGENTS.md: añade la capa Infrastructure a la descripción de la arquitectura y la regla de
   dependencias (puede usar Models y Helpers; Models, Helpers y Data no pueden usarla).
3. Crea 02-DOCS/decisiones/capa-infrastructure.md con las decisiones de la sección 1 del plan y
   el criterio: Helpers = utilidades puras; Infrastructure = disco, procesos, preferencias y
   registro.
4. CONTEXT.md: quita «Reorganizar Helpers» de lo pendiente y anota la decisión.
5. Haz grep de rutas o namespaces antiguos (GestorSolicitudes.Helpers para los nueve tipos
   movidos) en README, AGENTS, 02-DOCS y .opencode, y corrígelos.

Mensaje del commit: docs: actualizar la estructura y documentar la capa Infrastructure
Reglas: actualiza CONTEXT.md en el mismo commit y no hagas push.
```

H5.2: ejecutar `graphify update .` a mano, `sonarcloud-gate` y revisar el gate en el PR.

---

## 4. Pruebas manuales

Al terminar H2.3 y al terminar H4.2, arrancar la aplicación en Windows: abrir la ventana, cambiar de idioma y reiniciar para comprobar que se recuerda, abrir un adjunto, exportar un CSV recordando el separador y lanzar una segunda copia.

## 5. Riesgos

| Riesgo | Cuándo | Mitigación |
|--------|--------|------------|
| Un `using` olvidado rompe la compilación en un fichero poco visitado | H2.1 a H2.3 | Cada commit compila y pasa los tests; el prompt manda revisar producción y tests. |
| Un fichero movido depende de una capa que `Infrastructure` no puede usar | H2.1 a H2.3 | Comprobación con `grep` antes de mover; si aparece, parar y avisar. |
| Las reglas de la capa nueva pasan vacías | H1.1 a H2.3 | Test canario en H3.1. |
| El nombre de carpeta `Infrastructure/` de los tests choca con el de la capa | H4.1 | Se divide en `Support/` y `Architecture/` antes de mover los tests de la capa. |
| IDE0130 avisa tras cambiar los namespaces | H2.1 a H2.3 | Carpeta y namespace de la capa coinciden; el aviso lo detecta. |

## 6. Fuera de este plan

- Subdividir `Views/` en `Windows/` y `Controls/`.
- Reubicar `Traducciones` y el enum `Idioma` (hoy en `Helpers`) si alguna vez se crea una capa de localización.
