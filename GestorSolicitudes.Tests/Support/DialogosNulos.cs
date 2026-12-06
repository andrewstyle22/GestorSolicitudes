namespace GestorSolicitudes.Tests;

using GestorSolicitudes.ViewModels;

/// <summary>
/// Diálogos que no muestran nada y devuelven la respuesta neutra: el valor por defecto de
/// <see cref="MainViewModelDePrueba.Crear"/>, para los tests que no comprueban avisos.
/// </summary>
internal sealed class DialogosNulos : IDialogoService
{
    public bool Confirmar(string mensaje, string titulo) => false;

    public ResultadoGuardar PreguntarGuardar(string mensaje, string titulo) => ResultadoGuardar.Cancelar;

    public void Avisar(string mensaje, string titulo)
    {
    }

    public void Informar(string mensaje, string titulo)
    {
    }

    public void Error(string mensaje, string titulo)
    {
    }

    public string? ElegirFichero(string titulo, string filtro) => null;

    public string? ElegirDestino(string titulo, string filtro, string nombrePropuesto) => null;

    public char? ElegirSeparadorCsv(char actual) => null;

    public void AbrirEnlace(string url)
    {
    }

    public void VerAdjunto(string ruta)
    {
    }
}
