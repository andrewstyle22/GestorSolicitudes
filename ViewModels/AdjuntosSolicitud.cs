namespace GestorSolicitudes.ViewModels;

using System.IO;
using GestorSolicitudes.Data;
using GestorSolicitudes.Helpers;
using GestorSolicitudes.Infrastructure;
using GestorSolicitudes.Models;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Adjunta, quita y abre el CV y la carta. El contenido pendiente vive en el editor hasta
/// guardar; al abrir solo se lee el BLOB de <see cref="DocumentosSolicitud"/> si no hay copia
/// pendiente. El visor y los diálogos se piden por <see cref="IDialogoService"/>.
/// </summary>
internal sealed class AdjuntosSolicitud
{
    private readonly AppDbContext db;
    private readonly IDialogoService dialogo;
    private readonly string carpetaTemporales;

    internal AdjuntosSolicitud(
        AppDbContext db,
        IDialogoService dialogo,
        string? carpetaTemporales = null)
    {
        this.db = db;
        this.dialogo = dialogo;
        this.carpetaTemporales = carpetaTemporales ?? TemporalesAdjuntos.Carpeta;
    }

    /// <summary>CV y carta se adjuntan igual: solo cambian el contenido y el nombre.</summary>
    internal void Adjuntar(TipoAdjunto tipo, SolicitudEdicionViewModel? edicion)
    {
        if (edicion is null)
        {
            return;
        }

        string? origen = this.dialogo.ElegirFichero(
            Localizacion.Texto(tipo == TipoAdjunto.Cv ? "Dialogo.SeleccionaCv" : "Dialogo.SeleccionaCarta"),
            Localizacion.Texto("Dialogo.FiltroAdjuntos"));
        if (origen is null)
        {
            return;
        }

        try
        {
            Asignar(edicion, tipo, LectorAdjuntos.Leer(origen), Path.GetFileName(origen));
        }
        catch (DocumentoDemasiadoGrandeException)
        {
            this.dialogo.Avisar(
                Localizacion.Texto("Mensaje.AdjuntoDemasiadoGrande"),
                Localizacion.Texto("Titulo.Adjunto"));
        }
        catch (Exception ex)
        {
            this.dialogo.Error(
                string.Format(Localizacion.Texto("Mensaje.NoSePudoAdjuntar"), ex.Message),
                Localizacion.Texto(Traducciones.ClaveError));
        }
    }

    /// <summary>Quita el documento del editor; el cambio solo llega a la base al guardar.</summary>
    internal static void Quitar(TipoAdjunto tipo, SolicitudEdicionViewModel? edicion)
    {
        if (edicion is not null)
        {
            Asignar(edicion, tipo, null, null);
        }
    }

    /// <summary>
    /// Abre el CV o la carta en el visor. Usa el contenido pendiente del editor y, si no lo hay,
    /// el guardado en la base; lo escribe en un temporal porque el visor abre ficheros. Avisa si
    /// la candidatura no tiene ese documento o si el guardado supera el límite de tamaño.
    /// </summary>
    internal void Abrir(TipoAdjunto? tipo, SolicitudEdicionViewModel? edicion, long? solicitudId)
    {
        if (edicion is null || tipo is not TipoAdjunto documento)
        {
            return;
        }

        bool esCv = documento == TipoAdjunto.Cv;
        byte[]? contenido = esCv ? edicion.CvContenido : edicion.CartaContenido;
        string? nombre = esCv ? edicion.NombreOriginalCv : edicion.NombreOriginalCarta;

        try
        {
            contenido ??= this.DocumentoGuardado(documento, solicitudId);
            if (contenido is null || string.IsNullOrWhiteSpace(nombre))
            {
                this.dialogo.Informar(
                    Localizacion.Texto("Mensaje.SinAdjuntoOYaNoExiste"),
                    Localizacion.Texto("Titulo.Adjunto"));
                return;
            }

            string ruta = TemporalesAdjuntos.Escribir(nombre, contenido, this.carpetaTemporales);
            try
            {
                this.dialogo.VerAdjunto(ruta);
            }
            catch
            {
                // El visor no llegó a abrirse: su copia temporal no se queda huérfana.
                TemporalesAdjuntos.LimpiarDocumento(ruta, this.carpetaTemporales);
                throw;
            }
        }
        catch (DocumentoDemasiadoGrandeException)
        {
            this.dialogo.Avisar(
                Localizacion.Texto("Mensaje.AdjuntoGuardadoDemasiadoGrande"),
                Localizacion.Texto("Titulo.Adjunto"));
        }
        catch (Exception ex)
        {
            this.dialogo.Avisar(
                string.Format(Localizacion.Texto("Mensaje.NoSePudoAbrirFichero"), ex.Message),
                Localizacion.Texto(Traducciones.ClaveError));
        }
    }

    /// <summary>
    /// Contenido guardado del documento, proyectando solo esa columna y sin seguimiento: la fila
    /// no se necesita después y no debe quedar en el contexto. La longitud se comprueba antes de
    /// traer el BLOB y se lanza <see cref="DocumentoDemasiadoGrandeException"/> si supera el límite.
    /// </summary>
    private byte[]? DocumentoGuardado(TipoAdjunto tipo, long? solicitudId)
    {
        if (solicitudId is not long id || id == 0)
        {
            return null;
        }

        IQueryable<DocumentosSolicitud> fila = this.db.Set<DocumentosSolicitud>()
            .AsNoTracking()
            .Where(d => d.SolicitudId == id);
        int? longitud = tipo == TipoAdjunto.Cv
            ? fila.Select(d => d.Cv == null ? (int?)null : d.Cv.Length).FirstOrDefault()
            : fila.Select(d => d.Carta == null ? (int?)null : d.Carta.Length).FirstOrDefault();
        if (longitud > AdjuntosHelper.TamanoMaximoBytes)
        {
            throw new DocumentoDemasiadoGrandeException();
        }

        return tipo == TipoAdjunto.Cv
            ? fila.Select(d => d.Cv).FirstOrDefault()
            : fila.Select(d => d.Carta).FirstOrDefault();
    }

    private static void Asignar(
        SolicitudEdicionViewModel edicion,
        TipoAdjunto tipo,
        byte[]? contenido,
        string? nombre)
    {
        if (tipo == TipoAdjunto.Cv)
        {
            edicion.CvContenido = contenido;
            edicion.NombreOriginalCv = nombre;
        }
        else
        {
            edicion.CartaContenido = contenido;
            edicion.NombreOriginalCarta = nombre;
        }
    }
}
