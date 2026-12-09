namespace GestorSolicitudes.Tests;

using System.IO;
using GestorSolicitudes.Infrastructure;
using GestorSolicitudes.ViewModels;

public class ViewModelCsvTests
{
    // ---------------- Exportación CSV ----------------
    [Fact]
    public void TryEscribir_EnRutaValidaGuardaElContenido()
    {
        using var db = TestDb.NuevoContexto();
        db.Solicitudes.Add(new SolicitudBuilder().ConEmpresa("ACME").ConPuesto("Dev").Construir());
        db.SaveChanges();
        var exportacion = new ExportacionCsv(db, new DialogosNulos(), new Reloj());
        string ruta = Path.Combine(TestDb.NuevaCarpeta(), "salida.csv");

        bool escrito = exportacion.TryEscribir(ruta, out Exception? error);

        Assert.True(escrito);
        Assert.Null(error);
        string csv = File.ReadAllText(ruta);
        Assert.Contains(Localizacion.Texto("Csv.Empresa"), csv);
        Assert.Contains("ACME", csv);
    }

    [Fact]
    public void TryEscribir_EnRutaInvalidaDevuelveElFalloEnVezDeLanzarlo()
    {
        using var db = TestDb.NuevoContexto();
        var exportacion = new ExportacionCsv(db, new DialogosNulos(), new Reloj());
        string ruta = Path.Combine(TestDb.NuevaCarpeta(), "no", "existe", "salida.csv");

        Assert.False(exportacion.TryEscribir(ruta, out Exception? error));
        Assert.NotNull(error);
    }

    [Fact]
    public void Construir_ConLaMismaFechaDesempataPorIdDescendente()
    {
        using var db = TestDb.NuevoContexto();
        var fecha = new DateTime(2024, 5, 1, 0, 0, 0, DateTimeKind.Unspecified);
        db.Solicitudes.Add(new SolicitudBuilder().ConEmpresa("Antigua").ConPuesto("Dev").ConFechaSolicitud(fecha).Construir());
        db.SaveChanges();
        db.Solicitudes.Add(new SolicitudBuilder().ConEmpresa("Nueva").ConPuesto("Dev").ConFechaSolicitud(fecha).Construir());
        db.SaveChanges();
        var exportacion = new ExportacionCsv(db, new DialogosNulos(), new Reloj());

        string[] filas = exportacion.Construir().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

        Assert.True(
            Array.FindIndex(filas, f => f.Contains("Nueva")) < Array.FindIndex(filas, f => f.Contains("Antigua")),
            "La solicitud con el Id mayor debe ir primero cuando comparten fecha.");
    }

    [Fact]
    public void ExportarCsv_InformaLasFilasEscritasAunqueLaCabeceraEsteDesfasada()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso
        {
            DestinoElegido = Path.Combine(TestDb.NuevaCarpeta(), "salida.csv"),
            SeparadorCsvElegido = ';',
        };
        using var vm = MainViewModelDePrueba.Crear(
            db,
            dialogo: dialogo,
            rutaPreferenciaCsv: Path.Combine(TestDb.NuevaCarpeta(), "csv.txt"));
        db.Solicitudes.Add(new SolicitudBuilder().ConEmpresa("ACME").ConPuesto("Dev").Construir());
        db.Solicitudes.Add(new SolicitudBuilder().ConEmpresa("ACME").ConPuesto("Dev").Construir());
        db.SaveChanges();

        vm.ExportarCsvCommand.Execute(null);

        // TotalSolicitudes sigue en 0: el aviso cuenta lo que se escribe, no la cabecera.
        Assert.Equal(string.Format(Localizacion.Texto("Csv.ExportadasN"), 2), Assert.Single(dialogo.Informes));
    }
}
