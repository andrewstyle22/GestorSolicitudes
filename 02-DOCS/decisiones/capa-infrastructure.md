# La capa Infrastructure

`Helpers/` tenía 18 ficheros que mezclaban utilidades puras con acceso a disco, procesos, preferencias
del usuario y registro de errores. Se separa la infraestructura en una capa propia para que la regla
de arquitectura diga algo: `Helpers` no toca el sistema; `Infrastructure` sí.

## Criterio

- **`Helpers` = utilidades puras.** Funciones sin estado externo ni efectos sobre el sistema: recortar
  listas, normalizar y escapar texto, construir CSV, validar enlaces, traducir enums y textos.
- **`Infrastructure` = disco, procesos, preferencias del usuario y registro.** Todo lo que lee o
  escribe ficheros, abre el visor, guarda una preferencia en `%APPDATA%` o escribe `errores.log`.

## Qué se mueve

| Capa | Ficheros |
|------|----------|
| `Infrastructure` (9) | `AdjuntosHelper`, `DocumentoDemasiadoGrandeException`, `DocumentoHelper`, `InstanciaUnica`, `LectorAdjuntos`, `PreferenciaCsv`, `PreferenciaIdioma`, `RegistroErrores`, `TemporalesAdjuntos` |
| `Helpers` (9) | `ColumnasHelper`, `CsvExportador`, `EmbudoHelper`, `Enlaces`, `EnumHelper`, `EstadisticasSolicitud`, `Paginador`, `TextoHelper`, `Traducciones` (con el enum `Idioma`) |

`ColumnasHelper` escribe una preferencia en `%APPDATA%`, pero se queda en `Helpers`: la preferencia
pertenece al selector de columnas de la interfaz y el plan de la mudanza no lo incluyó. Si molesta
ahí, moverlo es un cambio de una línea más sus tests.

## Regla de dependencias

`Infrastructure` puede depender de `Models` y de `Helpers`. `Models`, `Helpers` y `Data` no pueden
depender de `Infrastructure`. `Infrastructure` no puede depender de `Data`, `Converters`,
`ViewModels` ni `Views`. El Núcleo, `ViewModels` y `Views` pueden usarla.

## Por qué una capa plana

Carpeta `Infrastructure/` y namespace `GestorSolicitudes.Infrastructure`, sin subcarpetas. ArchUnitNET
solo reconoce un nivel de namespace (`GestorSolicitudes.Infrastructure.<tipo>`), e IDE0130 exige que
carpeta y namespace coincidan; subdividirla dejaría tipos fuera de la regla o convertiría el aviso en
error de compilación.

## Cómo se vigila

- `ArquitecturaTests` define la capa y sus dos reglas (nadie de abajo la usa; ella no toca las capas
  superiores).
- Un test canario comprueba que contiene sus nueve tipos: si una mudanza futura la deja vacía, las
  reglas pasarían sin comparar nada.
- `FuentesTests` enumera `Infrastructure/` entre las carpetas de capa y comprueba que ve
  `RegistroErrores.cs` y `LectorAdjuntos.cs`.
- Los tests de la capa viven en `GestorSolicitudes.Tests/Infrastructure/`, con el namespace
  `GestorSolicitudes.Tests`.

## Fuera de alcance

- `Traducciones` y el enum `Idioma` siguen en `Helpers`, para que los helpers puedan traducir. Si
  algún día hay una capa de localización, se reubican.
- Subdividir `Views/` en `Windows/` y `Controls/`.
