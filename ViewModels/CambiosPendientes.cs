namespace GestorSolicitudes.ViewModels;

using GestorSolicitudes.Data;
using GestorSolicitudes.Models;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Resuelve los cambios sin guardar al salir de la candidatura abierta: Guardar, Descartar o
/// Cancelar. Recibe el guardado ya montado porque cerrar el panel y recargar la lista siguen
/// siendo cosa de <see cref="MainViewModel"/>.
/// </summary>
internal sealed class CambiosPendientes
{
    private readonly AppDbContext db;
    private readonly IDialogoService dialogo;

    internal CambiosPendientes(AppDbContext db, IDialogoService dialogo)
    {
        this.db = db;
        this.dialogo = dialogo;
    }

    /// <summary>
    /// Devuelve si se puede continuar con la acción pedida: sin cambios o guardados, sí;
    /// descartados, sí tras la misma limpieza que Cancelar; Cancelar, no.
    /// </summary>
    internal bool Resolver(SolicitudEdicionViewModel? editor, Solicitud? solicitud, Func<bool> guardar)
    {
        // Un guardado fallido deja la entidad abierta modificada en EF aunque el búfer se haya
        // recargado. Solo cuenta la solicitud abierta: otra fila sucia no debe pedir guardar esta.
        if (editor is null
            || (!editor.HayCambios
                && (solicitud is null
                    || this.db.Entry(solicitud).State is EntityState.Unchanged or EntityState.Detached)))
        {
            return true;
        }

        switch (this.dialogo.PreguntarGuardar(
            Localizacion.Texto("Mensaje.CambiosSinGuardar"),
            Localizacion.Texto("Titulo.CambiosSinGuardar")))
        {
            case ResultadoGuardar.Guardar:
                return guardar();
            case ResultadoGuardar.Descartar:
                this.Descartar();
                return true;
            default:
                return false;
        }
    }

    /// <summary>
    /// Tira los cambios del búfer y desengancha lo que EF tenía en seguimiento, para que la
    /// próxima consulta vuelva a leer de la base.
    /// </summary>
    /// <remarks>
    /// Se vacía el contexto entero a propósito: un guardado fallido deja la solicitud modificada
    /// y sus hitos y documentos añadidos, y <see cref="GestorSolicitudes.Models.DocumentosSolicitud"/> no tiene
    /// navegación desde <see cref="GestorSolicitudes.Models.Solicitud"/>. Desenganchar solo la fila abierta dejaría
    /// esas filas pendientes y el siguiente guardado las escribiría.
    /// </remarks>
    internal void Descartar() => this.db.ChangeTracker.Clear();
}
