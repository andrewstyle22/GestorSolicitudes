namespace GestorSolicitudes.ViewModels;

using GestorSolicitudes.Data;
using GestorSolicitudes.Helpers;
using GestorSolicitudes.Infrastructure;

/// <summary>
/// Copia la base entera al fichero que elija el usuario. La copia la hace
/// <see cref="CopiaSeguridadDb"/> y los avisos van por <see cref="IDialogoService"/>.
/// </summary>
internal sealed class CopiaSeguridad
{
    private readonly AppDbContext db;
    private readonly IDialogoService dialogo;
    private readonly Reloj reloj;

    internal CopiaSeguridad(AppDbContext db, IDialogoService dialogo, Reloj reloj)
    {
        this.db = db;
        this.dialogo = dialogo;
        this.reloj = reloj;
    }

    /// <summary>
    /// Pide el destino y copia la base; si cancela no escribe nada y si falla avisa.
    /// </summary>
    internal void Copiar()
    {
        string? destino = this.dialogo.ElegirDestino(
            Localizacion.Texto("Titulo.CopiaSeguridad"),
            "SQLite (*.db)|*.db",
            $"solicitudes-{this.reloj.Hoy:yyyy-MM-dd}.db");

        if (destino is null)
        {
            return;
        }

        try
        {
            CopiaSeguridadDb.Copiar(this.db.Ruta, destino);
        }
        catch (Exception ex)
        {
            this.dialogo.Error(
                string.Format(Localizacion.Texto("Mensaje.NoSePudoCopiarBase"), ex.Message),
                Localizacion.Texto(Traducciones.ClaveError));
            return;
        }

        this.dialogo.Informar(
            string.Format(Localizacion.Texto("Mensaje.CopiaSeguridadGuardada"), destino),
            Localizacion.Texto("Titulo.CopiaSeguridad"));
    }
}
