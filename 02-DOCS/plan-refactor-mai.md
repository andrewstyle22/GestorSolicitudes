# Plan de refactorización: plan-refactor-mai

## Objetivo

Convertir los hallazgos de la auditoría en mejoras pequeñas, verificables y reversibles.
No cambia la funcionalidad visible ni las decisiones deliberadas del proyecto.

## Estado base

- `dotnet test GestorSolicitudes.slnx --no-restore`: 764 tests correctos, 0 fallidos.
- Compilación: correcta en `net10.0-windows10.0.19041`.
- Cobertura existente: 95,87 % de líneas y 87,10 % de ramas, pero el XML conserva rutas de `net8.0-windows10.0.19041` y no debe usarse como baseline net10 actual.
- Hay trabajo ajeno en `graphify-out/` y `informe_graphify.md`; no se elimina ni se revierte.

## Reglas comunes

- Una etapa termina con build, tests, formato y un commit separado.
- Una etapa no contiene cambios independientes sin relación entre sí.
- Las tareas largas se subdividen en tareas S/M de 1-5 ficheros.
- Se conservan: nombres públicos, estados actuales, modelo de amenazas, un único `AppDbContext`, edición por búfer y localización es/en/de.
- No se introducen migraciones EF por nombre si una etapa solo cambia el guardián de esquema.
- Las preferencias y datos reales no se usan en tests.

## Dependencias principales

1. Baseline y guardas de esquema.
2. Consolidación de esquema e historial de reapertura.
3. Extracción del `MainViewModel` y mejora del ciclo de vida del contexto.
4. CI y Graphify.
5. Cobertura actualizada y cierre de deuda conocida.

---

## Etapa 1: Baseline verificable y pruebas faltantes

### 1.1 Congelar el estado actual

**Cambios:**
- Registrar baseline net10 de build, tests y cobertura.
- Identificar los resultados actuales de línea y rama sin mezclar artefactos antiguos.
- Añadir a la documentación solo los datos verificados.

**Criterios:**
- [x] Hay una ejecución net10 documentada de build y tests.
- [x] Se genera una cobertura nueva y distinta del XML conservado.
- [x] Los artefactos generados quedan fuera de los cambios de la aplicación.

**Verificación:**
- `dotnet build`
- `dotnet test`
- Comprobar los totales de cobertura.

**Estimación:** XS. **Archivos probables:** ninguno de producción; reportes temporales.

### 1.2 Añadir pruebas de esquema como guardas generales

**Cambios:**
- Preparar una base antigua que represente `Solicitud`, `Evento` y `DocumentosSolicitud`.
- Diseñar el test de conciliación para todas las entidades mapeadas por EF.
- Excluir deliberadamente propiedades `[NotMapped]` y columnas calculadas.

**Criterios:**
- [x] El test falla si falta una columna de `Evento`.
- [x] El test sigue cubriendo `Solicitud` y `DocumentosSolicitud`.
- [x] El test no usa rutas de `%APPDATA%` ni `%TEMP%`.

**Verificación:**
- `dotnet test --filter "FullyQualifiedName~VerificarColumnasTests"`

**Estimación:** M. **Archivos probables:** `GestorSolicitudes.Tests/Data/VerificarColumnasTests.cs`, `Data/EsquemaDb.cs`.

**Dependencias:** 1.1.

## Punto de control 1

- [x] Baseline actual registrado: 765 tests y cobertura net10 del 95,78 % de líneas y 90,05 % de ramas.
- [x] Test general de esquema preparado, incluyendo `Evento` y `DocumentosSolicitud`.
- [x] Build y suite net10 verdes.

---

## Etapa 2: Esquema robusto para todas las entidades

### 2.1 Hacer dinámico el inventario de columnas

**Cambios:**
- Obtener tablas y columnas desde el modelo EF de `AppDbContext`.
- Comparar modelo con `PRAGMA table_info` para todas las tablas existentes.
- Mantener los `ALTER TABLE` parametrizados o generados solo desde metadatos EF.
- Evitar cambios dinámicos que ataquen nombres o tipos no controlados.

**Criterios:**
- [x] `Evento` forma parte del contraste general.
- [x] Las tablas nuevas se crean sin perder columnas antiguas.
- [x] Una columna EF nueva recibe una estrategia aditiva basada en el tipo SQLite del modelo.
- [x] La base antigua sigue normalizando motivos al arrancar.

**Verificación:**
- Tests SQLite temporales de columnas existentes y nuevas.
- Test de cascada de documentos.
- Suite completa.

**Estimación:** M. **Archivos probables:** `Data/EsquemaDb.cs`, `Data/AppDbContext.cs`, test de esquema.

### 2.2 Separar creación, actualización y normalización

**Cambios:**
- Mantener `EnsureCreated` como mecanismo vigente si no se aprueba EF Migrations en esta etapa.
- Separar métodos internos por responsabilidad: crear tabla, detectar columnas, normalizar datos.
- Mantener el arranque en una operación legible y predecible.

**Criterios:**
- [x] `VerificarColumnasFaltantes` mantiene separado el guardián y la normalización de motivos.
- [x] `NormalizarMotivosDeCierre` sigue siendo idempotente.
- [x] Las operaciones fallidas mantienen el comportamiento actual de registro y aviso.

**Verificación:**
- Tests de esquema y arranque existentes.
- `dotnet test` completo.

**Estimación:** S/M. **Archivos probables:** `Data/EsquemaDb.cs`, `App.xaml.cs`, tests de Data/Core.

**Dependencias:** 1.2.

## Punto de control 2

- [x] Todas las entidades EF existentes participan en el guardián de esquema.
- [x] No se pierden columnas conocidas en bases existentes.
- [x] Sin tocar rutas reales ni preferencias reales en tests.

---

## Etapa 3: Evolución controlada del historial

### 3.1 Dar persistencia a datos duraderos de reapertura

**Cambios:**
- Agregar al modelo solo una representación persistente mínima necesaria para conservar reaperturas.
- Evaluar una colección o tabla de reaperturas frente a metadatos repetidos; no guardar texto libre en eventos como única fuente.
- Actualizar editor, EF, esquema, CSV y traducciones solo si la decisión afecta la UI.

**Criterios:**
- [x] No desaparece el historial al borrar el hito de reapertura.
- [x] La última reapertura sigue sirviendo a `DiasProceso` e insignia mediante `FechaReapertura`.
- [x] Los datos antiguos cargan con fallback al hito existente; no se borra ni migra texto destructivamente.
- [x] Se conserva el contrato actual de `MotivoRechazo`.

**Verificación:**
- Tests de modelo de reapertura.
- Tests de persistencia y recarga EF.
- Tests de CSV si se expone fecha/historial.

**Estimación:** L. Debe subdividirse antes de implementar.

### 3.2 Subdivisión recomendada para reapertura

1. Definir y probar el modelo persistente mínimo.
2. Incorporar el guardián de columna/tablas.
3. Conectar edición y reapertura al nuevo almacenamiento.
4. Actualizar recarga, CSV y eliminación de hitos.

**Estimación total:** M por sub-tarea.

**Dependencias:** Etapa 2.

### 3.3 Derivar el resumen de reapertura por fecha

**Cambios:**
- Seleccionar la reapertura por fecha persistida o por orden estable, no por posición accidental de colección.
- Mantener un empate determinista si varias reaperturas tienen la misma fecha.

**Criterios:**
- [x] `ReaperturaResumen` usa la entidad persistente y no cambia al reordenar o borrar hitos.
- [x] Sigue seleccionado el último registro persistente vigente.
- [x] Los tests cubren inserción, persistencia, borrado de hito y cascada.

**Verificación:**
- `SolicitudEdicionTests`, tests de modelo y tests de CSV.

**Estimación:** S.

**Dependencias:** 3.1 o una representación persistente disponible.

### 3.4 Confirmación al borrar hitos

**Cambios:**
- Solicitar confirmación antes de eliminar un hito existente.
- Reutilizar `IDialogoService`; no usar `MessageBox` en ViewModels.
- Conservar cancelación sin mutar entidad ni borrador.

**Criterios:**
- [x] Borrar hito persistido muestra confirmación.
- [x] Cancelar no cambia el búfer.
- [x] Confirmar mantiene baja hasta Guardar.
- [x] Nuevo hito sin persistir no pide confirmación ni intenta borrar una fila EF.

**Verificación:**
- Tests de diálogo, editor y persistencia.

**Estimación:** S/M.

**Dependencias:** Ninguna directa; puede ejecutarse junto con la reapertura si se coordina el editor.

## Punto de control 3

- [x] Reapertura persistente mediante entidad `Reapertura` aprobada y probada.
- [x] Resumen persistente independiente del hito editable.
- [x] Eliminación de hitos confirmada.
- [x] Suite completa verde.

---

## Etapa 4: Extraer responsabilidades de `MainViewModel`

### 4.1 Extraer un coordinador de paginación

**Cambios:**
- Extraer `Paginador` existente o un ViewModel auxiliar sin introducir dependencias hacia Views.
- Mantener ordenación sobre lista filtrada completa y repaginado.
- Mantener rangos y selección actual.

**Criterios:**
- [x] `Paginador` ya concentra el recorte puro y `MainViewModel` solo lo conecta con filtros y selección.
- [x] Los tests de paginación y ordenación siguen pasando.
- [x] La selección tras paginar sigue coherente.

**Estimación:** M. **Archivos probables:** `ViewModels/MainViewModel.cs`, `ViewModels/` y tests de paginación/ordenación.

### 4.2 Extraer el flujo de embudo

**Cambios:**
- Encapsular ventana, granularidad, desplazamiento y refresco del embudo.
- Mantener actualización al guardar o borrar.

**Criterios:**
- [x] El embudo deja de mezclar estado de tabla y cálculo gráfico en `EmbudoViewModel`.
- [x] Los tests de periodos y conteos siguen pasando.
- [x] `MainViewModel` conserva los bindings delegando el estado y los comandos del embudo.

**Estimación:** M.

### 4.3 Extraer guardado y reapertura

**Cambios:**
- Separar validación, aplicación del búfer, confirmaciones y persistencia en servicios/componenentes internos.
- Mantener `MainViewModel` como coordinador público de comandos.
- Conservar la recarga del editor tras cualquier fallo.

**Criterios:**
- [x] `TryGuardar`, reapertura y persistencia ya no concentran todas las decisiones en un método monolítico.
- [x] Cambiar fila, Nueva, Duplicar, copia y cerrar siguen usando una sola compuerta.
- [x] Fallos conservan el contenido pendiente de documentos.
- [x] `ChangeTracker.HasChanges()` sigue detectando entidad sucia tras fallo.

**Estimación:** L. Debe subdividirse antes de editar.

### 4.4 Subdividir guardado/reapertura

1. Extraer validación y aplicación del búfer.
2. Extraer persistencia y recarga tras error.
3. Extraer resolución Guardar/Descartar/Cancelar.
4. Extraer confirmación y persistencia de reapertura.

**Dependencias:** Ninguna con 3.4; coordinar si ambas cambian el editor.

**Verificación global:**
- Todos los tests `ViewModelDialogosTests`, `ViewModelTests`, adjuntos, CSV y copia.
- Suite completa.

### 4.5 Extraer exportación CSV y documentos

**Cambios:**
- Encapsular selección de separador, destino, exportación y adjuntos pendientes.
- Mantener `IDialogoService` como frontera de UI.
- Mantener el separador preferido y límites de 2 MB.

**Criterios:**
- [x] CSV no vive junto a filtros y CRUD si puede extraerse sin romper bindings.
- [x] Documentos siguen almacenándose como BLOB y cargándose solo al abrir.
- [x] Los tests de fórmulas, nombre y tamaño siguen pasando.

**Estimación:** M.

### 4.6 Reducir tamaño y acoplamiento final

**Cambios:**
- Revisar tamaño de `MainViewModel` y extraer solo responsables restantes claros.
- No dividir por cantidad arbitraria ni crear clases vacías.
- Mantener namespaces actuales y arquitectura hacia abajo.

**Criterios:**
- [x] `MainViewModel` deja de superar el umbral conocido de 1400 líneas o queda documentada una excepción justificada.
- [x] No aparecen dependencias desde ViewModels a Views o Converters.
- [x] ArchUnitNET verde.

**Resultado:** `MainViewModel` baja de 964 a 940 líneas. La copia de seguridad sale a `ViewModels/CopiaSeguridad` (diálogo, destino, copia y avisos) y el comando conserva el cierre del menú y la compuerta de cambios. Lo que queda (selección, guardián de cambios, recarga, filtros y orden) es coordinación entre piezas ya extraídas: separarla exigiría mover bindings del XAML sin dueño claro.

**Estimación:** S/M.

**Dependencias:** 4.1-4.5.

## Punto de control 4

- [x] Paginación, embudo, guardado, CSV y documentos tienen límites claros.
- [x] Paginación cubierta por `Paginador` y coherencia derivada de flechas completada.
- [x] `MainViewModel` coordinado y reducido.
- [x] Tests de cambios sin guardar y reapertura siguen intactos.

---

## Etapa 5: Alcance correcto del cambio tracker

### 5.1 Definir el límite del contexto de sesión

**Cambios:**
- Revisar cada uso de `AppDbContext` para preservar un único contexto en sesión salvo operaciones probadas que deban ser aisladas.
- Sustituir `ChangeTracker.Clear()` global solo si existe una API más precisa para invalidar el búfer.
- Mantener `Clear()` si sigue siendo la única garantía completa de descartar cambios.

**Criterios:**
- [x] Se identifica qué entidades necesitan desengancharse al descartar.
- [x] Si se cambia el descarte global, otro panel no pierde entidades por efecto lateral.
- [x] Los tests de fallo y reintento siguen pasando.

**Verificación:**
- Tests de `ChangeTracker` y persistencia.
- Tests de cambios pendientes sin tocar otros paneles.

**Resultado:** Se mantiene `ChangeTracker.Clear()`. Un guardado fallido deja la solicitud modificada, sus hitos añadidos en `Eventos` y la fila añadida de `DocumentosSolicitud`, que no tiene navegación desde `Solicitud`; desenganchar solo la fila abierta dejaría esas filas para el siguiente `SaveChanges`. El contexto sigue siendo uno por sesión (`App.xaml.cs`); `EsquemaDb` y `CopiaSeguridadDb` abren conexiones propias de arranque y copia, y el embudo, CSV y adjuntos no dejan entidades que otro panel use. Test nuevo: `DescartarTrasGuardadoFallido_NoDejaHitosNiDocumentosFantasma`. 775 tests verdes.

**Estimación:** M.

**Dependencias:** Etapa 4.3 para que el flujo de guardado pueda medirse de forma aislada.

## Punto de control 5

- [x] Cambio de contexto probado y sin desenganchar entidades ajenas.
- [x] Reintentos no duplican reaperturas ni hitos.

---

## Etapa 6: Completar deuda de adjuntos y migración

### 6.1 Eliminar ambigüedad en el resultado de migración

**Cambios:**
- Mantener el compromiso: confirmar copia antes de borrar disco.
- Mejorar informes de pendientes grandes, ausentes e ilegibles sin retrasar el arranque.
- Evitar avisos repetidos solo si el modelo de archivo puede conocer que el intento no cambió.

**Criterios:**
- [x] Un fichero no se borra hasta confirmarse la escritura en base.
- [x] Rutas ilegibles y fuera de carpeta permanecen intactas.
- [x] Un archivo >2 MB no se reintenta de forma destructiva.
- [x] El resultado del arranque sigue registrando fallos sin lanzar.

**Resultado:** `MigradorAdjuntos.Migrar` devuelve `MigradorAdjuntos.Resultado`, que clasifica cada adjunto intentado en migrados, demasiado grandes, ausentes, ilegibles y fuera de la carpeta; `App` solo consume `DemasiadoGrandes` para el aviso agrupado y el resto queda en el registro con su motivo. No se añade supresión de avisos repetidos: el sistema de ficheros no puede saber si el intento cambió algo, así que cada arranque vuelve a avisar y a registrar lo pendiente. Tests: los casos existentes afirman ahora la lista concreta del resultado. 775 tests verdes.

**Estimación:** M.

### 6.2 Consolidar límites de adjuntos

**Cambios:**
- Mantener `AdjuntosHelper.TamanoMaximoBytes` como única fuente.
- Reutilizar `LectorAdjuntos.Leer` en adjuntar, migrar y abrir.
- Mantener 2 MB y `FileShare.Read`.

**Criterios:**
- [x] Todos los límites usan la misma constante.
- [x] Los límites exactos tienen tests.
- [x] No se reserva memoria antes de comprobar tamaño.

**Estimación:** S/M.

### 6.3 Verificar temporales y múltiples instancias

**Cambios:**
- Mantener limpieza solo por instancia principal y limpieza al cerrar el visor.
- Revisar casos de proceso muerto, visor abierto y cambio de usuario.

**Criterios:**
- [x] La segunda instancia no borra temporales de la primera.
- [x] La primera instancia no deja documentos abiertos sin limpieza al salir.
- [x] Las pruebas temporales no usan rutas reales.

**Resultado:** Revisados los tres casos. Proceso muerto: la primera instancia limpia la carpeta al arrancar (y la segunda no, porque `LimpiarSiEsPrimera` recibe su `EsPrimera`). Visor abierto: la segunda copia no toca nada y la primera borra la copia concreta al cerrar el visor y la carpeta entera en `OnExit`. Cambio de usuario: `%TEMP%` es por usuario, así que no hay ruta compartida que borrar. Se corrige un hueco: si `IDialogoService.VerAdjunto` lanzaba, la copia temporal quedaba huérfana; ahora `AdjuntosSolicitud.Abrir` la borra antes de propagar el aviso. `MainViewModelDePrueba.Crear` crea una carpeta temporal si el test no pasa una, para que ningún test escriba en `%TEMP%` real por olvido. Tests: `LimpiarSiEsPrimera_ConDosInstancias_LaSegundaConservaLoDeLaPrimera` y el fallo del visor comprueba que la carpeta queda vacía. 776 tests verdes.

**Estimación:** S/M.

**Dependencias:** Ninguna externa; puede ejecutarse en paralelo con otras etapas pequeñas.

## Punto de control 6

- [x] Migración probada sin pérdida de archivos.
- [x] Límite de 2 MB unificado.
- [x] Temporales seguros entre instancias.

---

## Etapa 7: Endurecer CI y publicación

### 7.1 Reducir CI a un flujo único

**Cambios:**
- Decidir si `dotnet-desktop.yml` se elimina o se conserva por packaging específico.
- Si se conserva, que tenga propósito distinto y no duplique build/tests de SonarCloud.
- Actualizar protección de rama tras la decisión.

**Criterios:**
- [x] Un solo workflow hace formato/build/tests si no existe una diferencia funcional.
- [x] SonarCloud conserva análisis y cobertura.
- [ ] La protección de rama exige los checks reales vigentes.

**Resultado:** `dotnet-desktop.yml` se elimina: no publicaba nada, solo repetía build y tests. Sus dos compuertas exclusivas pasan a `sonarcloud.yml`, que queda como único workflow con los mismos disparos de antes (push a `master` y pull request): formato, build, tests con cobertura y umbral del 90 % de líneas, y análisis de SonarCloud. Queda para GitHub marcar `SonarCloud / build` como check obligatorio y retirar `CI / build`; `gh` no está autenticado aquí y la protección de rama no se toca desde el repositorio. `dotnet format --verify-no-changes` sin cambios y 776 tests verdes.

**Estimación:** S/M.

### 7.2 Aplicar mínimo privilegio y acciones reproducibles

**Cambios:**
- Añadir `permissions: contents: read`.
- Añadir `persist-credentials: false`.
- Fijar acciones por SHA.
- Fijar versión de `dotnet-sonarscanner`.
- Mantener `SONAR_TOKEN` solo en entorno secreto y no imprimirlo.

**Criterios:**
- [x] No hay permisos innecesarios de workflows.
- [x] Acciones críticas no usan tags mutables.
- [x] Scanner con versión reproducible.
- [x] `global.json` y setup-dotnet usan la misma versión .NET si se introduce global.json.

**Resultado:** `sonarcloud.yml` declara `permissions: contents: read` y las tres acciones quedan fijadas por SHA con el tag en un comentario (`actions/checkout` v5.1.0, `actions/setup-dotnet` v5.4.0, `actions/setup-java` v5.7.0). `checkout` usa `persist-credentials: false`. `setup-dotnet` lee `global.json` (entrada `global-json-file`), así que la versión del SDK tiene una sola fuente y no pueden desalinearse; la máquina local resuelve 10.0.404 con el `rollForward` ya declarado. El scanner se instala con `--version 12.1.0`. `SONAR_TOKEN` llega por entorno y el script lo lee con `$env:SONAR_TOKEN` en vez de interpolar el secreto, así que no aparece en el script generado ni en la salida; el token sigue siendo obligatorio en `begin` y `end`. Queda pendiente de GitHub marcar `SonarCloud / build` como check obligatorio. `dotnet test` 776 tests verdes.

**Estimación:** M.

**Dependencias:** 7.1.

### 7.3 Verificar packaging autocontenido

**Cambios:**
- Mantener configuración de publicación en `Properties/PublishProfiles/PublicacionExeUnico.pubxml`.
- Evitar que `SelfContained` global fuerce `win-x64` en builds normales.
- Validar publicación desde CI solo si esa salida forma parte de la entrega.

**Criterios:**
- [x] Build normal conserva compatibilidad de tests.
- [x] Publicación única genera ejecutable esperado.
- [x] No aparecen nuevos warnings MSB3270.

**Resultado:** `SelfContained`, `RuntimeIdentifier`, `PublishSingleFile` e `IncludeNativeLibrariesForSelfExtract` solo viven en `PublicacionExeUnico.pubxml`, así que el build normal sigue en AnyCPU/MSIL: `dotnet test` deja 776 tests verdes sin MSB3270. `dotnet publish GestorSolicitudes.csproj -p:PublishProfile=PublicacionExeUnico` genera `bin\publish\exe-unico\GestorSolicitudes.exe` autocontenido de 207 MB y su XML de documentación, sin warnings; hay que apuntar al proyecto porque publicar la solución avisa NETSDK1198 (el proyecto de tests no tiene ese perfil). El CI no publica: la salida no forma parte de la entrega.

**Estimación:** S/M.

## Punto de control 7

- [x] Hay un único propósito claro por workflow.
- [x] Permisos mínimos y versiones reproducibles.
- [x] Publicación sigue funcionando.

---

## Etapa 8: Graphify y documentación coherente

### 8.1 Resolver artefactos Graphify versionados

**Cambios:**
- Elegir una política: quitar `graphify-out/` del seguimiento y conservarlo ignorado, o añadirlo a seguimiento con actualización automática.
- Eliminar artefactos antiguos solo de la decisión elegida y sin tocar datos ajenos.
- Añadir documentación breve del comando y versión del grafo.

**Criterios:**
- [x] Git no muestra cambios rutinarios de `graphify-out/` si se considera generado.
- [x] `informe_graphify.md` solo se conserva si es producto de revisión versionado.
- [x] No quedan aristas documentales a rutas antiguas.

**Resultado:** `graphify-out/` sale del seguimiento con `git rm -r --cached` y sigue ignorado; los ficheros se conservan en disco sin cambios. `informe_graphify.md` corresponde al commit `54b0827`, no es un producto de revisión versionado y queda ignorado sin borrarse. `CONTEXT.md` documenta el comando y la versión (Graphify 0.9.121).

**Estimación:** XS/S.

### 8.2 Actualizar semántica y etiquetas

**Cambios:**
- Reextraer documentación tras cambios de código con backend LLM disponible.
- Ejecutar `graphify update .` y revisar comunidades afectadas.
- Actualizar o retirar `DialogosNulos` en referencias antiguas.

**Criterios:**
- [x] `AGENTS.md`, `CONTEXT.md`, `README.md` y planes no dejan aristas a rutas inexistentes.
- [x] Las comunidades tienen nombres útiles o se registran como pendientes.
- [x] El informe generado coincide con el commit actual.

**Resultado:** `graphify update .` reextrae 43 de 139 ficheros y deja 2190 nodos, 6544 aristas y 107 comunidades; el informe ya no menciona `dotnet-desktop.yml`, que el paso 7.1 borró. `graphify label . --missing-only --backend=groq` nombra las 111 comunidades (antes solo 25 tenían nombre): «SonarCloud CI workflow» sustituye a «Desktop build workflow» e «InstanciaUnica», «MigradorAdjuntos», «GuardadoSolicitud», «EmbudoViewModel», «DialogosNulos», «RelojFijo» o «Reorganización del proyecto en carpetas» aparecen ya. Trece conservan el nombre del nodo central, que no describe el grupo (`Fact`, `Theory`, `List`, `DateTime`, `system_io`, `Application`, `Resultado`, `Dias`, `SolicitudBuilder.SolicitudBuilder`, `MainViewModel.MainViewModel`, `Solicitud.Solicitud`): quedan pendientes. `DialogosNulos` sigue existiendo en `GestorSolicitudes.Tests/Support` y sus tres referencias son las vigentes, así que no hay nada que retirar. Una pasada por `AGENTS.md`, `CONTEXT.md`, `README.md` y `02-DOCS/` deja solo rutas vivas o menciones históricas de ficheros borrados; `plan-refactor-carpetas.md` y `plan-refactor-helpers.md` se anotan como retirados (historial en git) en `decisiones/reorganizacion-en-carpetas.md`.

**Estimación:** S/M.

**Dependencias:** Cambios posteriores a 02-DOCS y código; dejar como etapa final.

## Punto de control 8

- [x] Estado Graphify coincide con el árbol actual.
- [x] Los artefactos generados siguen una política clara.

---

## Etapa 9: Cobertura y Sonar finales

### 9.1 Ejecutar cobertura net10 vigente

**Cambios:**
- Eliminar o sustituir el XML antiguo para no confundir resultados.
- Ejecutar cobertura con el mismo filtro usado por CI.
- Revisar líneas, ramas y métodos por módulo, no solo porcentaje total.

**Criterios:**
- [x] Cobertura reporta `net10.0-windows10.0.19041`.
- [x] Umbral de línea 90 % sigue verde.
- [x] Las ramas nuevas tienen pruebas aunque no cambie el total.

**Resultado:** Se borra `coverage.opencover.xml` (net8) y el duplicado `coverage-net10.opencover.xml`; la cobertura se regenera con los parámetros del CI (`CollectCoverage`, opencover, umbral 90 % de línea) en un único `GestorSolicitudes.Tests/coverage.opencover.xml`, que apunta a `net10.0-windows10.0.19041` y no menciona net8. 776 tests verdes; 96,31 % líneas, 89,93 % ramas y 95,34 % métodos. Por módulo (líneas/ramas): Models 99,25/96,99, Helpers 99,25/86,30, ViewModels 100/97,45, Data 94,09/76,92, Infrastructure 88,46/91,94, Converters 100/87,50 y MigradorAdjuntos 96,47/87,50. Quedan por debajo Views 68,52/38,89 y las clases del Núcleo `CulturaApp` y `Localizacion` (arranque WPF y textos, sin pruebas de UI). Las ramas sin cubrir restantes son guardas defensivas, patrones de tipo y setters de EF (`CulturaApp`, `Localizacion`, `SolicitudEdicionViewModel`, `EsquemaDb`, `TemporalesAdjuntos`); las clases extraídas en las etapas 3-7 están al 100 % de líneas y al menos al 96 % de ramas (`Reapertura` solo deja los setters de EF sin ejecutar), así que no hay ramas nuevas sin prueba.

**Estimación:** S.

### 9.2 Auditoría Sonar dirigida

**Cambios:**
- Revisar solo hallazgos nuevos relacionados con refactorización.
- Evitar suprimir reglas sin justificación técnica.
- Mantener `S1144`, `S2077`, `S1192` y los suppressions existentes dentro de su alcance real.

**Criterios:**
- [x] Quality Gate verde.
- [x] No hay suppressions nuevos por comodidad.
- [x] Los nuevos suppressions incluyen razón y alcance mínimo.

**Resultado:** El gate «Sonar way» está en `OK`: cobertura de código nuevo 95,1 % (umbral 80 %), duplicación 0 % (umbral 3 %), ratings de fiabilidad, seguridad y mantenibilidad en A y hotspots revisados al 100 %. SonarCloud no tiene hallazgos posteriores a la refactorización: los cinco abiertos son avisos INFO de analizadores Roslyn (`IDE0028` en `ColumnasViewModel`, `SYSLIB1045` y tres `CA1859` en `ArquitecturaTests`) creados en septiembre y octubre, sin efecto en el gate; se revisan y se dejan fuera. Los nueve `SuppressMessage` vigentes llevan justificación y alcance mínimo: `S1144` por miembro en `Evento` y `Reapertura` (EF escribe por campo), `S1192` en `Traducciones` (clave y valor se repiten por idioma) y `S2077` en las dos consultas de `EsquemaDb` (ALTER TABLE no admite parámetros y los nombres salen del modelo EF); el único añadido durante el plan es el `S2077` de `SincronizarColumnasDeEntidades` (paso 2.2), con su razón explícita. Barrido local de S2930, S3267 y S6602 sin coincidencias.

**Estimación:** S/M.

**Dependencias:** Todas las etapas anteriores.

## Punto de control 2

- [x] Todas las entidades conocidas del modelo participan en el guardián de esquema.
- [x] `Evento` crea su tabla y se contrasta con sus columnas EF.
- [x] Build y suite net10 verdes.

---

## Punto de control final

- [x] 764 tests o más pasan sin fallos.
- [x] Cobertura net10 vigente supera el umbral acordado.
- [x] Build y formato verdes.
- [x] SonarCloud verde.
- [x] ArchUnitNET verde.
- [x] Graphify actualizado o retirado según decisión.
- [x] Workflows únicos y endurecidos.
- [x] No quedan archivos ajenos modificados por el plan.

**Resultado:** `dotnet test` deja 776 tests verdes en `net10.0-windows10.0.19041`, incluidos los de `ArquitecturaTests`, y `dotnet format --verify-no-changes` sale con código 0. La cobertura vigente es la del paso 9.1 (96,31 % líneas, 89,93 % ramas) y el gate SonarCloud sigue en `OK` (paso 9.2). `.github/workflows` solo contiene `sonarcloud.yml`, con mínimo privilegio y acciones fijadas por SHA (pasos 7.1 y 7.2). El grafo se actualizó en el paso 8.2 y los dos commits posteriores solo tocan documentación. El árbol de trabajo está limpio: no hay ficheros ajenos al plan. Con esto se cierra el plan.

---

## Riesgos y mitigaciones

| Riesgo | Impacto | Mitigación |
|---|---|---|
| Partir `MainViewModel` rompe bindings | Alto | Extracción por responsables y ejecución de todos los tests ViewModel; conservar nombres públicos hasta retirar solo tras verificar |
| Cambiar reapertura pierde historia | Alto | Probar bases antiguas y recarga EF; migración aditiva sin borrar hitos |
| Esquema dinámico aplica tipos incorrectos | Alto | Partir solo de metadatos EF mapeados y tipos permitidos; tests SQLite temporales |
| CI endurecido rompe Sonar | Medio | Cambiar workflows en una rama y verificar ambos eventos push/PR |
| Graphify reescribe artefactos ajenos | Medio | Ejecutar actualización solo después de aprobar política de seguimiento |
| Cobertura antigua engaña | Medio | Generar y revisar reporte net10 vigente antes de cerrar |

## Decisiones pendientes que requieren aprobación humana

No bloquean el plan inicial:

- ¿La reapertura debe ganar entidad persistente propia o basta otra representación minimal?
- Resuelta: `dotnet-desktop.yml` se elimina. No empaquetaba nada; solo repetía build y tests y aportaba formato y umbral de cobertura, que pasan a `sonarcloud.yml`.
- ¿`graphify-out/` se deja ignorado o se versiona de forma controlada?
- ¿El proyecto adopta EF Migrations ahora o mantiene `EnsureCreated` + actualizaciones aditivas?

## Orden recomendado de ejecución

1. Etapa 1: baseline y guardas.
2. Etapa 2: esquema general.
3. Etapa 5: alcance del tracker si el guardado se va a tocar.
4. Etapa 4: reducir `MainViewModel`.
5. Etapa 3: historial de reapertura.
6. Etapa 6: adjuntos.
7. Etapa 7: CI.
8. Etapa 8: Graphify.
9. Etapa 9: cierre de cobertura y Sonar.
