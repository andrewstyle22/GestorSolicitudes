# Plan de reorganización en carpetas

Mueve los 38 `.cs` de capa que hoy están sueltos en la raíz a las carpetas `Models/`, `Data/`, `Helpers/`, `Converters/`, `ViewModels/` y `Views/`, y agrupa los tests por capa. **No cambia comportamiento ni namespaces de producción**: los namespaces ya coinciden con las carpetas de destino. El diseño y sus razones están en `02-DOCS/decisiones/reorganizacion-en-carpetas.md`.

En la raíz quedan `App.xaml`, `App.xaml.cs`, `InternalsVisibleTo.cs` y el Núcleo (`CulturaApp`, `Localizacion`, `ManejadorErrores`, `MigradorAdjuntos`), además de los metadatos del proyecto.

---

## 1. Decisiones tomadas

| # | Tema | Decisión |
|---|------|----------|
| 1 | Alcance | Una carpeta por capa, sin subcarpetas dentro de las capas. `Views/` se queda plano. |
| 2 | Namespaces | Los de producción no cambian. Los tests mantienen `GestorSolicitudes.Tests`, con IDE0130 desactivado solo para `GestorSolicitudes.Tests/**`. |
| 3 | `Helpers/` | Se queda con 18 ficheros. Reorganizarlo (capa plana nueva de infraestructura, con su regla de arquitectura) se hará en otra refactorización, al terminar esta. |
| 4 | Nombres de carpeta de test | En inglés: `Models`, `Data`, `Helpers`, `ViewModels`, `Views`, `Core` (el Núcleo) e `Infrastructure`. |
| 5 | Ficheros de publicación | `ClickOnceProfile.pubxml` y la carpeta `Properties/` los crea Visual Studio con el proyecto; no forman parte del árbol de este plan. |
| 6 | Orden | `FuentesTests` se hace independiente de la estructura **antes** de mover nada. IDE0130 se activa al final. |

---

## 2. Reglas de cada commit

1. `dotnet test` en verde (los avisos son errores), incluidos `ArquitecturaTests` y `FuentesTests`.
2. `dotnet format GestorSolicitudes.slnx --verify-no-changes`.
3. Mover siempre con `git mv`: el commit debe verse como renombrados, sin cambios de contenido.
4. En los commits de mover ficheros, ningún `namespace` ni `using` cambia. Si algo exige tocarlos, parar y avisar.
5. `sonarcloud-gate` local antes de commitear.
6. Mensaje en español; un commit, una idea reversible. El push lo hace el autor; el agente no hace push.
7. Al terminar cada paso se actualiza `CONTEXT.md` en el mismo commit.

Tamaño estimado: **S** (<20 ficheros movidos o <50 líneas), **M** (más).

---

## 3. Commits y prompts

### Etapa C0. Preparación

| # | Commit | Tam. |
|---|--------|------|
| C0.1 | `docs: plan de la reorganización en carpetas` | S |

```
Lee CONTEXT.md y haz solo este commit de documentación, sin tocar código.

1. Copia plan-refactor-carpetas.md a 02-DOCS/ y reorganizacion-en-carpetas.md a
   02-DOCS/decisiones/.
2. Actualiza CONTEXT.md: plan en curso 02-DOCS/plan-refactor-carpetas.md (leer solo la sección
   en curso), etapas C0 a C6 pendientes (C0.1 hecha al terminar este commit), siguiente paso
   concreto C1.1. Añade en «Decisiones vigentes» las seis decisiones de la sección 1 del plan.
   En «Fuera del plan», quita la entrada de la reorganización en carpetas y añade: «Reorganizar
   Helpers (capa plana nueva de infraestructura con su regla en ArquitecturaTests), cuando
   termine la reorganización en carpetas». No quites ningún otro dato.

Mensaje del commit: docs: plan de la reorganización en carpetas
Reglas: actualiza CONTEXT.md en el mismo commit y no hagas push.
```

### Etapa C1. Preparar los tests

| # | Commit | Tam. |
|---|--------|------|
| C1.1 | `test: hacer FuentesTests independiente de la estructura` | M |

```
Lee CONTEXT.md y haz solo este commit. No muevas ningún fichero.

FuentesTests lee los .cs de producción asumiendo que están en la raíz (TopDirectoryOnly) y los
de test en el primer nivel del proyecto de tests. Tras mover ficheros a carpetas esas listas
quedarían vacías y las reglas pasarían sin comprobar nada. Hay que hacerlo independiente de la
estructura, y que siga en verde antes y después de las mudanzas.

1. FicherosDeCodigo(): enumera los .cs de la raíz y de cada carpeta de capa (Models, Data,
   Helpers, Converters, ViewModels, Views), todos con SearchOption.TopDirectoryOnly, y omite las
   carpetas que aún no existan. No uses AllDirectories sobre la raíz: metería bin/, obj/ y el
   proyecto de tests.
2. FicherosDelModeloDeVista(): clasifica por el namespace declarado
   (GestorSolicitudes.ViewModels) sobre FicherosDeCodigo(), no por la carpeta.
3. FicherosDeTest(): recorre de forma recursiva GestorSolicitudes.Tests excluyendo bin y obj.
4. Las rutas a Views/, App.xaml y el csproj no cambian.
5. Añade tests canario para que ninguna mudanza futura deje una regla vacía: FicherosDeCodigo()
   contiene MainViewModel.cs, Solicitud.cs y AppDbContext.cs;
   FicherosDelModeloDeVista() contiene MainViewModel.cs y SolicitudEdicionViewModel.cs;
   FicherosDeTest() contiene ArquitecturaTests.cs y FuentesTests.cs.

Mensaje del commit: test: hacer FuentesTests independiente de la estructura
Reglas: dotnet test y dotnet format --verify-no-changes en verde, sonarcloud-gate local,
actualiza CONTEXT.md en el mismo commit y no hagas push.
```

### Etapa C2. Models y Data

| # | Commit | Tam. |
|---|--------|------|
| C2.1 | `refactor: mover Models y Data a sus carpetas` | S |

```
Lee CONTEXT.md y haz solo este commit. Usa git mv; no cambies ningún namespace ni using.

- Models/: DatosOferta.cs, DocumentosSolicitud.cs, EmbudoPeriodo.cs, Enumeraciones.cs,
  EstadoSolicitudExtensiones.cs, Evento.cs, Solicitud.cs.
- Data/: AppDbContext.cs, EsquemaDb.cs.

Comprueba que el namespace de cada fichero movido coincide con su carpeta
(GestorSolicitudes.Models y GestorSolicitudes.Data) y que el csproj no necesita cambios.

Mensaje del commit: refactor: mover Models y Data a sus carpetas
Reglas: dotnet test (incluidos ArquitecturaTests y FuentesTests) y dotnet format
--verify-no-changes en verde, sonarcloud-gate local, actualiza CONTEXT.md en el mismo commit y
no hagas push.
```

### Etapa C3. Helpers

| # | Commit | Tam. |
|---|--------|------|
| C3.1 | `refactor: mover Helpers a su carpeta` | M |

```
Lee CONTEXT.md y haz solo este commit. Usa git mv; no cambies ningún namespace ni using.

Helpers/: AdjuntosHelper.cs, ColumnasHelper.cs, CsvExportador.cs,
DocumentoDemasiadoGrandeException.cs, DocumentoHelper.cs, EmbudoHelper.cs, Enlaces.cs,
EnumHelper.cs, EstadisticasSolicitud.cs, InstanciaUnica.cs, LectorAdjuntos.cs, Paginador.cs,
PreferenciaCsv.cs, PreferenciaIdioma.cs, RegistroErrores.cs, TemporalesAdjuntos.cs,
TextoHelper.cs, Traducciones.cs.

Comprueba que el namespace de cada uno coincide con la carpeta (GestorSolicitudes.Helpers). Si
alguno declara otro namespace, para y avísame antes de moverlo.

Mensaje del commit: refactor: mover Helpers a su carpeta
Reglas: dotnet test y dotnet format --verify-no-changes en verde, sonarcloud-gate local,
actualiza CONTEXT.md en el mismo commit y no hagas push.
```

### Etapa C4. Converters, ViewModels y Views

| # | Commit | Tam. |
|---|--------|------|
| C4.1 | `refactor: mover Converters y ViewModels a sus carpetas` | M |
| C4.2 | `refactor: mover DialogoService a Views` | S |

```
Lee CONTEXT.md y haz solo este commit. Usa git mv; no cambies ningún namespace ni using.

- Converters/: ColoresEstado.cs, Convertidores.cs.
- ViewModels/: Adjunto.cs, ColumnaItem.cs, ColumnasViewModel.cs, DialogosNulos.cs,
  EventoViewModel.cs, IDialogoService.cs, MainViewModel.cs, SolicitudEdicionViewModel.cs.

Comprueba que cada namespace coincide con su carpeta.

Mensaje del commit: refactor: mover Converters y ViewModels a sus carpetas
Reglas: dotnet test y dotnet format --verify-no-changes en verde, sonarcloud-gate local,
actualiza CONTEXT.md en el mismo commit y no hagas push.
```

```
Lee CONTEXT.md y haz solo este commit. Mueve con git mv DialogoService.cs a Views/ (su
namespace ya es GestorSolicitudes.Views). IDialogoService y DialogosNulos se quedan en
ViewModels. No cambies ningún namespace ni using.

Mensaje del commit: refactor: mover DialogoService a Views
Reglas: dotnet test y dotnet format --verify-no-changes en verde, sonarcloud-gate local,
actualiza CONTEXT.md en el mismo commit y no hagas push.
```

### Etapa C5. Tests por capa

Solo cambian de carpeta; el namespace sigue siendo `GestorSolicitudes.Tests` (no hace falta ningún `using` nuevo). `FuentesTests` calcula la raíz a partir de `AppContext.BaseDirectory`, así que no depende de en qué carpeta esté.

| # | Commit | Tam. |
|---|--------|------|
| C5.1 | `refactor: agrupar los tests de Models, Data, Core e Infrastructure` | S |
| C5.2 | `refactor: agrupar los tests de Helpers` | S |
| C5.3 | `refactor: agrupar los tests de ViewModels y Views` | S |

```
Lee CONTEXT.md y haz solo este commit. Usa git mv dentro de GestorSolicitudes.Tests; no cambies
ningún namespace ni using.

- Models/: SolicitudBuilder.cs, SolicitudBuilderTests.cs, SolicitudTests.cs.
- Data/: AppDbContextTests.cs, DocumentosSolicitudTests.cs, NormalizarMotivosTests.cs,
  VerificarColumnasTests.cs.
- Core/: LocalizacionTests.cs, ManejadorErroresTests.cs, MigradorAdjuntosTests.cs.
- Infrastructure/: ArquitecturaTests.cs, DialogoFalso.cs, TestDb.cs,
  ViewModelTestExtensions.cs.

Mensaje del commit: refactor: agrupar los tests de Models, Data, Core e Infrastructure
Reglas: dotnet test y dotnet format --verify-no-changes en verde, sonarcloud-gate local,
actualiza CONTEXT.md en el mismo commit y no hagas push.
```

```
Lee CONTEXT.md y haz solo este commit. Usa git mv dentro de GestorSolicitudes.Tests; no cambies
ningún namespace ni using.

Helpers/: CsvExportadorTests.cs, DocumentoHelperTests.cs, EmbudoHelperTests.cs, EnlacesTests.cs,
EnumHelperTests.cs, EstadisticasSolicitudTests.cs, InstanciaUnicaTests.cs,
LectorAdjuntosTests.cs, PaginadorTests.cs, PreferenciaCsvTests.cs, PreferenciaIdiomaTests.cs,
RegistroErroresTests.cs, TemporalesAdjuntosTests.cs, TextoYCsvTests.cs.

Mensaje del commit: refactor: agrupar los tests de Helpers
Reglas: dotnet test y dotnet format --verify-no-changes en verde, sonarcloud-gate local,
actualiza CONTEXT.md en el mismo commit y no hagas push.
```

```
Lee CONTEXT.md y haz solo este commit. Usa git mv dentro de GestorSolicitudes.Tests; no cambies
ningún namespace ni using.

- ViewModels/: ColumnasTests.cs, DialogosNulosTests.cs, EstadisticasConsultaTests.cs,
  EventoViewModelTests.cs, SolicitudEdicionTests.cs, ViewModelAdjuntosTests.cs,
  ViewModelCsvTests.cs, ViewModelDialogosTests.cs, ViewModelEmbudoTests.cs,
  ViewModelPaginacionTests.cs, ViewModelTests.cs.
- Views/: ConvertidorTests.cs, FuentesTests.cs, PestanasTests.cs.

Comprueba que en GestorSolicitudes.Tests no queda ningún .cs suelto en el primer nivel salvo, en
su caso, ficheros que no estén en esta lista; si queda alguno, dímelo antes de decidir su carpeta.

Mensaje del commit: refactor: agrupar los tests de ViewModels y Views
Reglas: dotnet test y dotnet format --verify-no-changes en verde, sonarcloud-gate local,
actualiza CONTEXT.md en el mismo commit y no hagas push.
```

### Etapa C6. Cierre

| # | Commit | Tam. |
|---|--------|------|
| C6.1 | `docs: actualizar la estructura en README y AGENTS` | S |
| C6.2 | `chore: activar IDE0130 como aviso` | S |
| C6.3 | `chore: pasada final de sonarcloud-gate` | S |

```
Lee CONTEXT.md y haz solo este commit de documentación, sin tocar código.

1. README.md, sección «Estructura»: sustituye la descripción de «los .cs viven en la raíz» por
   la nueva: las capas en Models/, Data/, Helpers/, Converters/, ViewModels/ y Views/, y en la
   raíz solo App, InternalsVisibleTo y el Núcleo (CulturaApp, Localizacion, ManejadorErrores y
   MigradorAdjuntos). Actualiza las rutas de los ficheros que se citen.
2. AGENTS.md, primer párrafo de «Arquitectura»: la misma frase. Añade que carpetas y
   namespaces coinciden en producción y que los tests mantienen GestorSolicitudes.Tests.
3. CONTEXT.md: anota la decisión y que la reorganización de Helpers queda pendiente.
4. Haz grep en README.md, AGENTS.md, 02-DOCS y .opencode de rutas antiguas (por ejemplo
   «MainViewModel.cs» sin carpeta) y corrígelas.

Mensaje del commit: docs: actualizar la estructura en README y AGENTS
Reglas: actualiza CONTEXT.md en el mismo commit y no hagas push.
```

```
Lee CONTEXT.md y haz solo este commit.

1. .editorconfig: añade dotnet_diagnostic.IDE0130.severity = warning (y
   dotnet_style_namespace_match_folder = true) y una sección [GestorSolicitudes.Tests/**.cs]
   con dotnet_diagnostic.IDE0130.severity = none.
2. Compila. Si IDE0130 avisa en producción, no lo arregles cambiando namespaces: dime qué fichero
   es y por qué.
3. Si el build pasa sin avisos, documéntalo en CONTEXT.md.

Mensaje del commit: chore: activar IDE0130 como aviso
Reglas: dotnet test y dotnet format --verify-no-changes en verde, sonarcloud-gate local,
actualiza CONTEXT.md en el mismo commit y no hagas push.
```

C6.3: pasa `sonarcloud-gate` y revisa el gate en el PR. Después, ejecuta `graphify update .` a mano.

---

## 4. Pruebas manuales

Tras C4.2 y al terminar C6.2, arrancar la aplicación en Windows (`dotnet run`): abrir la ventana, cambiar de pestaña, abrir un documento adjunto, exportar un CSV y cambiar de idioma.

## 5. Riesgos

| Riesgo | Cuándo | Mitigación |
|--------|--------|------------|
| Una regla de `FuentesTests` queda vacía sin que nadie lo note | C1.1 | Tests canario con ficheros concretos. |
| Un fichero declara un namespace distinto al de su carpeta | C2.1 a C4.2 | El prompt manda comprobarlo y parar. `ArquitecturaTests` es la red de seguridad. |
| IDE0130 con avisos como errores rompe el build | C6.2 | Se activa al final, con excepción para los tests. |
| El historial de git pierde los renombrados | Todos | `git mv` y commits sin cambios de contenido. |

## 6. Fuera de este plan

- Reorganizar `Helpers/` (18 ficheros que mezclan utilidades con infraestructura).
- Subdividir `Views/` en `Windows/` y `Controls/`.
