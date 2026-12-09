namespace GestorSolicitudes.ViewModels;

using System.IO;
using System.Text;
using GestorSolicitudes.Data;
using GestorSolicitudes.Helpers;
using GestorSolicitudes.Infrastructure;

/// <summary>
/// Exporta la tabla a CSV: pregunta el separador, recuerda la preferencia, pide el destino y
/// escribe. El formato y la consulta son de <see cref="CsvExportador"/>; los avisos y los
/// diálogos van por <see cref="IDialogoService"/>.
/// </summary>
internal sealed class ExportacionCsv
{
    private readonly AppDbContext db;
    private readonly IDialogoService dialogo;
    private readonly Reloj reloj;
    private readonly string rutaPreferencia;

    internal ExportacionCsv(
        AppDbContext db,
        IDialogoService dialogo,
        Reloj reloj,
        string? rutaPreferencia = null)
    {
        this.db = db;
        this.dialogo = dialogo;
        this.reloj = reloj;
        this.rutaPreferencia = rutaPreferencia ?? PreferenciaCsv.Ruta;
    }

    internal void Exportar()
    {
        char actual = PreferenciaCsv.LeerDe(this.rutaPreferencia) ?? PreferenciaCsv.PorDefecto;
        char? separador = this.dialogo.ElegirSeparadorCsv(actual);

        if (separador is null)
        {
            return;
        }

        PreferenciaCsv.GuardarEn(this.rutaPreferencia, separador.Value);

        string? destino = this.dialogo.ElegirDestino(
            Localizacion.Texto("Dialogo.ExportarCandidaturas"),
            "CSV (*.csv)|*.csv",
            $"solicitudes-{this.reloj.Hoy:yyyy-MM-dd}.csv");

        if (destino is null)
        {
            return;
        }

        if (!this.TryEscribir(destino, out Exception? error, separador.Value))
        {
            this.dialogo.Error(
                string.Format(Localizacion.Texto("Mensaje.NoSePudoExportar"), error!.Message),
                Localizacion.Texto(Traducciones.ClaveError));
            return;
        }

        this.dialogo.Informar(
            string.Format(Localizacion.Texto("Csv.ExportadasN"), this.db.Solicitudes.Count()),
            Localizacion.Texto("Titulo.ExportacionCompletada"));
    }

    /// <summary>
    /// Escribe el CSV. Devuelve <c>false</c> y el fallo en <paramref name="error"/> si no se pudo
    /// escribir, para que el comando avise sin lanzar.
    /// </summary>
    internal bool TryEscribir(string ruta, out Exception? error, char separador = PreferenciaCsv.PorDefecto)
    {
        try
        {
            File.WriteAllText(ruta, this.Construir(separador), new UTF8Encoding(true));
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex;
            return false;
        }
    }

    internal string Construir(char separador = PreferenciaCsv.PorDefecto) =>
        CsvExportador.Construir(
            this.db.Solicitudes
                .OrderByDescending(x => x.FechaSolicitud)
                .ThenByDescending(x => x.Id)
                .ToList(),
            separador);
}
