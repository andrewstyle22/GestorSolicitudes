namespace GestorSolicitudes.Models;

using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;

/// <summary>
/// Registro persistente de una reapertura: conserva el cierre anterior y la nota independiente
/// del hito editable del historial.
/// </summary>
public sealed class Reapertura
{
    private const string JustificacionEf = "EF Core escribe esta propiedad por campo";

    private Reapertura()
    {
    }

    public Reapertura(
        DateTime fecha,
        EstadoSolicitud estadoAnterior,
        DateTime? fechaCierreAnterior,
        MotivoRechazo? motivoAnterior,
        EstadoSolicitud estadoNuevo,
        string cierreAnterior,
        string nota)
    {
        this.Fecha = fecha;
        this.EstadoAnterior = estadoAnterior;
        this.FechaCierreAnterior = fechaCierreAnterior;
        this.MotivoAnterior = motivoAnterior;
        this.EstadoNuevo = estadoNuevo;
        this.Nota = nota;
        this.Descripcion = $"Antes: {cierreAnterior}. {nota}";
    }

    [SuppressMessage("Major Code Smell", "S1144:Unused private types or members should be removed", Justification = JustificacionEf)]
    public int Id { get; private set; }

    [SuppressMessage("Major Code Smell", "S1144:Unused private types or members should be removed", Justification = JustificacionEf)]
    public int SolicitudId { get; private set; }

    [SuppressMessage("Major Code Smell", "S1144:Unused private types or members should be removed", Justification = JustificacionEf)]
    public Solicitud? Solicitud { get; private set; }

    public DateTime Fecha { get; private set; }

    public EstadoSolicitud EstadoAnterior { get; private set; }

    public DateTime? FechaCierreAnterior { get; private set; }

    public MotivoRechazo? MotivoAnterior { get; private set; }

    public EstadoSolicitud EstadoNuevo { get; private set; }

    [MaxLength(Solicitud.LongitudMaximaNotaReapertura)]
    public string Nota { get; private set; } = string.Empty;

    public string Descripcion { get; private set; } = string.Empty;
}
