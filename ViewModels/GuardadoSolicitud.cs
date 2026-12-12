namespace GestorSolicitudes.ViewModels;

using GestorSolicitudes.Data;
using GestorSolicitudes.Helpers;
using GestorSolicitudes.Models;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Lleva el guardado del panel de detalle: valida el búfer, lo aplica a la entidad, confirma
/// la reapertura y persiste. La fila, el panel y la recarga de la lista siguen siendo cosa de
/// <see cref="MainViewModel"/>.
/// </summary>
internal sealed class GuardadoSolicitud
{
    private readonly AppDbContext db;
    private readonly IDialogoService dialogo;

    internal GuardadoSolicitud(AppDbContext db, IDialogoService dialogo)
    {
        this.db = db;
        this.dialogo = dialogo;
    }

    /// <summary>
    /// Guarda la candidatura abierta. Devuelve si se guardó; si falta un dato, se cancela la
    /// confirmación de reapertura o falla el guardado, deja el búfer recargado y devuelve false.
    /// </summary>
    internal bool TryGuardar(Solicitud solicitud, SolicitudEdicionViewModel? edicion)
    {
        if (!this.Validar(edicion))
        {
            return false;
        }

        // Validar ya ha comprobado que hay un editor válido.
        SolicitudEdicionViewModel edicionAbierta = edicion!;
        if (!this.AplicarCambiosDelEditor(solicitud, edicionAbierta))
        {
            return false;
        }

        bool esDuplicado = solicitud.Id == 0 && solicitud.SolicitudAnteriorId is not null;
        if (esDuplicado)
        {
            AnadirSufijoDuplicado(solicitud);
        }

        bool esNueva = this.PrepararNueva(solicitud);

        if (!this.Persistir(esNueva ? solicitud : null, esNueva ? edicionAbierta : null))
        {
            RecargarTrasFallo(solicitud, edicionAbierta);
            return false;
        }

        // Se busca después de guardar: si la base no responde, el error ya lo ha contado Persistir.
        Solicitud? candidaturaRepetida = esNueva && !esDuplicado ? this.BuscarCandidaturaRepetida(solicitud) : null;
        if (candidaturaRepetida is not null)
        {
            string motivo = candidaturaRepetida.MotivoRechazo is MotivoRechazo motivoRechazo
                ? string.Format(
                    Localizacion.Texto("Mensaje.CandidaturaRepetidaMotivo"),
                    EnumHelper.Descripcion(motivoRechazo))
                : string.Empty;
            this.dialogo.Avisar(
                string.Format(
                    Localizacion.Texto("Mensaje.CandidaturaRepetida"),
                    candidaturaRepetida.FechaSolicitud.ToString("d", Localizacion.CulturaActual),
                    EnumHelper.Descripcion(candidaturaRepetida.Estado),
                    motivo),
                Localizacion.Texto("Titulo.CandidaturaRepetida"));
        }

        return true;
    }

    /// <summary>Comprueba lo mínimo para guardar; si falta algo, avisa y deja el panel abierto.</summary>
    private bool Validar(SolicitudEdicionViewModel? edicion)
    {
        if (edicion?.Validar() == true)
        {
            return true;
        }

        this.dialogo.Avisar(
            Localizacion.Texto("Mensaje.FaltanDatos"),
            Localizacion.Texto("Titulo.FaltanDatos"));
        return false;
    }

    /// <summary>
    /// Añade el sufijo al nombre de la empresa para distinguir la copia. Si el nombre ya
    /// ocupa el máximo de la columna, se recorta para que el sufijo quepa.
    /// </summary>
    private static void AnadirSufijoDuplicado(Solicitud solicitud)
    {
        string sufijo = Localizacion.Texto("Duplicar.Sufijo");
        string empresa = solicitud.Empresa;

        // Un guardado fallido deja la entidad ya marcada: el reintento no repite el sufijo.
        if (empresa.EndsWith(sufijo, StringComparison.Ordinal))
        {
            return;
        }

        int maximo = Solicitud.LongitudMaximaIdentificacion - sufijo.Length;
        if (empresa.Length > maximo)
        {
            empresa = empresa[..maximo].TrimEnd();
        }

        solicitud.ActualizarIdentificacion(empresa + sufijo, solicitud.Puesto);
    }

    private bool AplicarCambiosDelEditor(Solicitud solicitud, SolicitudEdicionViewModel edicionSolicitud)
    {
        // La entidad manda: tras un guardado fallido ya está reabierta y el reintento
        // no debe repetir Reabrir ni pisar sus efectos con el búfer antiguo.
        bool reaperturaPendiente = solicitud.Estado.EstaCerrada() && !edicionSolicitud.Estado.EstaCerrada();
        if (reaperturaPendiente && !this.ConfirmarReapertura(solicitud, edicionSolicitud))
        {
            return false;
        }

        edicionSolicitud.AplicarA(solicitud, omitirEstado: reaperturaPendiente);
        if (reaperturaPendiente)
        {
            solicitud.Reabrir(
                edicionSolicitud.Estado,
                edicionSolicitud.NotaReapertura,
                edicionSolicitud.SeguimientoParaReapertura);
        }

        this.AplicarDocumentos(solicitud, edicionSolicitud);

        // El búfer no tiene la base: aquí se marca lo borrado para que desaparezca al guardar.
        foreach (Evento eliminado in edicionSolicitud.EventosEliminados)
        {
            this.db.Eventos.Remove(eliminado);
        }

        return true;
    }

    /// <summary>
    /// Vuelca a <c>DocumentosSolicitud</c> el contenido pendiente del editor. La fila se busca
    /// ahora y se crea si hace falta; sin contenido nuevo y sin nombre, el documento se quita.
    /// La candidatura nueva aún no tiene <c>Id</c> al aplicar el editor: su fila se escribe
    /// al guardar, ya con la clave asignada.
    /// </summary>
    private void AplicarDocumentos(Solicitud solicitud, SolicitudEdicionViewModel edicion)
    {
        if (solicitud.Id == 0)
        {
            return;
        }

        DocumentosSolicitud? documentos = this.db.Set<DocumentosSolicitud>().Find(solicitud.Id);
        if (documentos is null)
        {
            // Sin fila, solo hay algo que escribir si llega contenido nuevo.
            if (edicion.CvContenido is null && edicion.CartaContenido is null)
            {
                return;
            }

            documentos = new DocumentosSolicitud(solicitud.Id);
            this.db.Set<DocumentosSolicitud>().Add(documentos);
        }

        if (edicion.CvContenido is byte[] cv)
        {
            documentos.AsignarCv(cv);
        }
        else if (string.IsNullOrEmpty(edicion.NombreOriginalCv))
        {
            documentos.QuitarCv();
        }

        if (edicion.CartaContenido is byte[] carta)
        {
            documentos.AsignarCarta(carta);
        }
        else if (string.IsNullOrEmpty(edicion.NombreOriginalCarta))
        {
            documentos.QuitarCarta();
        }
    }

    private bool ConfirmarReapertura(Solicitud solicitud, SolicitudEdicionViewModel edicion)
    {
        string fechaCierre = solicitud.FechaCierre?.ToString("d", Localizacion.CulturaActual)
            ?? Localizacion.Texto("Mensaje.SinFechaCierre");
        string motivoCierre = solicitud.MotivoRechazo is MotivoRechazo motivo
            ? EnumHelper.Descripcion(motivo)
            : Localizacion.Texto("Mensaje.SinMotivoCierre");
        // La validación de la reapertura exige nota, así que aquí no es null.
        string nota = edicion.NotaReapertura!.Trim();
        string claveMensaje = solicitud.Estado == EstadoSolicitud.OfertaAceptada
            ? "Mensaje.ConfirmarReaperturaOfertaAceptada"
            : "Mensaje.ConfirmarReapertura";
        string mensaje = string.Format(
            Localizacion.Texto(claveMensaje),
            EnumHelper.Descripcion(solicitud.Estado),
            fechaCierre,
            motivoCierre,
            EnumHelper.Descripcion(edicion.Estado),
            nota);

        return this.dialogo.Confirmar(mensaje, Localizacion.Texto("Titulo.ConfirmarReapertura"));
    }

    /// <summary>
    /// Propone el seguimiento y, si la candidatura es nueva, la añade con su primer hito.
    /// Devuelve si era nueva.
    /// </summary>
    private bool PrepararNueva(Solicitud solicitud)
    {
        // Si el proceso sigue abierto y no se ha fijado cuando tocaria volver a
        // escribir, proponemos +7 dias desde el envio.
        solicitud.ProponerSeguimiento();

        if (solicitud.Id != 0)
        {
            return false;
        }

        this.db.Solicitudes.Add(solicitud);

        solicitud.RegistrarEnvio(Traducciones.Texto("Evento.CandidaturaEnviada"));
        return true;
    }

    private Solicitud? BuscarCandidaturaRepetida(Solicitud solicitud)
    {
        string empresa = TextoHelper.NormalizarBusqueda(solicitud.Empresa.Trim());
        string puesto = TextoHelper.NormalizarBusqueda(solicitud.Puesto.Trim());

        // SQLite no ignora tildes, así que la comparación normalizada va en memoria. Se consulta sin
        // seguimiento porque el aviso no puede depender de lo que Recargar haya dejado cargado, y se
        // descarta la propia candidatura, que ya está en la base cuando se llama a este método.
        return this.db.Solicitudes
            .AsNoTracking()
            .OrderByDescending(anterior => anterior.FechaSolicitud)
            .ThenByDescending(anterior => anterior.Id)
            .AsEnumerable()
            .FirstOrDefault(anterior =>
                anterior.Id != solicitud.Id
                && TextoHelper.NormalizarBusqueda(anterior.Empresa.Trim()) == empresa
                && TextoHelper.NormalizarBusqueda(anterior.Puesto.Trim()) == puesto);
    }

    /// <summary>Escribe los cambios; si la base falla, avisa y deja el panel abierto.</summary>
    private bool Persistir(Solicitud? candidaturaNueva = null, SolicitudEdicionViewModel? edicion = null)
    {
        try
        {
            this.db.SaveChanges();

            // La candidatura nueva recibe su Id en este primer guardado: sus documentos
            // se escriben justo después, ya con la clave a la que apuntar.
            if (candidaturaNueva is not null
                && edicion is not null
                && (edicion.CvContenido is not null || edicion.CartaContenido is not null))
            {
                this.AplicarDocumentos(candidaturaNueva, edicion);
                this.db.SaveChanges();
            }

            return true;
        }
        catch (Exception ex)
        {
            this.dialogo.Error(
                string.Format(Localizacion.Texto("Mensaje.NoSePudoGuardar"), ex.Message),
                Localizacion.Texto(Traducciones.ClaveError));
            return false;
        }
    }

    /// <summary>
    /// Recarga el búfer desde la entidad que ya tiene los efectos de CambiarEstado y Reabrir,
    /// para que el reintento no los repita, y conserva el contenido pendiente de los documentos.
    /// </summary>
    private static void RecargarTrasFallo(Solicitud solicitud, SolicitudEdicionViewModel edicion)
    {
        byte[]? cvPendiente = edicion.CvContenido;
        byte[]? cartaPendiente = edicion.CartaContenido;
        edicion.CargarDesde(solicitud);
        edicion.CvContenido = cvPendiente;
        edicion.CartaContenido = cartaPendiente;

        // La entidad sigue modificada en el contexto: el búfer recargado también tiene
        // cambios pendientes y salir de la candidatura debe avisar.
        edicion.ConservarCambios();
    }
}
