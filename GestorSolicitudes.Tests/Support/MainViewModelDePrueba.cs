namespace GestorSolicitudes.Tests;

using GestorSolicitudes.Data;
using GestorSolicitudes.Helpers;
using GestorSolicitudes.Infrastructure;
using GestorSolicitudes.ViewModels;

/// <summary>
/// Construye el ViewModel con diálogos nulos si el test no inyecta un falso, para no repetir
/// ese argumento en las decenas de tests que no comprueban avisos.
/// </summary>
internal static class MainViewModelDePrueba
{
    internal static MainViewModel Crear(
        AppDbContext db,
        string? rutaColumnas = null,
        IDialogoService? dialogo = null,
        Action<Idioma>? cambiarIdioma = null,
        string? rutaPreferenciaCsv = null,
        string? carpetaTemporales = null,
        Reloj? reloj = null) =>
        new(
            db,
            dialogo ?? new DialogosNulos(),
            rutaColumnas,
            cambiarIdioma,
            rutaPreferenciaCsv,
            carpetaTemporales ?? TestDb.NuevaCarpeta(),
            reloj);
}
