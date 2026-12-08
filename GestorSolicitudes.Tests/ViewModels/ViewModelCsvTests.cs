namespace GestorSolicitudes.Tests;

using System.IO;

public class ViewModelCsvTests
{
    // ---------------- Exportación CSV ----------------
    [Fact]
    public void EscribirCsv_EnRutaValidaGuardaElContenido()
    {
        using var db = TestDb.NuevoContexto();
        db.Solicitudes.Add(new SolicitudBuilder().ConEmpresa("ACME").ConPuesto("Dev").Construir());
        db.SaveChanges();
        using var vm = MainViewModelDePrueba.Crear(db);
        string ruta = Path.Combine(TestDb.NuevaCarpeta(), "salida.csv");

        bool escrito = vm.TryEscribirCsv(ruta, out Exception? error);

        Assert.True(escrito);
        Assert.Null(error);
        string csv = File.ReadAllText(ruta);
        Assert.Contains(Localizacion.Texto("Csv.Empresa"), csv);
        Assert.Contains("ACME", csv);
    }

    [Fact]
    public void EscribirCsv_EnRutaInvalidaDevuelveElFalloEnVezDeLanzarlo()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);
        string ruta = Path.Combine(TestDb.NuevaCarpeta(), "no", "existe", "salida.csv");

        Assert.False(vm.TryEscribirCsv(ruta, out Exception? error));
        Assert.NotNull(error);
    }

    [Fact]
    public void ConstruirCsv_ConLaMismaFechaDesempataPorIdDescendente()
    {
        using var db = TestDb.NuevoContexto();
        var fecha = new DateTime(2024, 5, 1, 0, 0, 0, DateTimeKind.Unspecified);
        db.Solicitudes.Add(new SolicitudBuilder().ConEmpresa("Antigua").ConPuesto("Dev").ConFechaSolicitud(fecha).Construir());
        db.SaveChanges();
        db.Solicitudes.Add(new SolicitudBuilder().ConEmpresa("Nueva").ConPuesto("Dev").ConFechaSolicitud(fecha).Construir());
        db.SaveChanges();
        using var vm = MainViewModelDePrueba.Crear(db);

        string[] filas = vm.ConstruirCsv().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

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
