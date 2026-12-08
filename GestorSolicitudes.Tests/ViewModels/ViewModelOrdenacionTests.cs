namespace GestorSolicitudes.Tests;

using GestorSolicitudes.Data;
using GestorSolicitudes.Models;

public class ViewModelOrdenacionTests
{
    private static readonly string[] EsperadoAscendente = { "Alfa", "Beta" };
    private static readonly string[] EsperadoDescendente = { "Zeta", "Mega" };
    private static readonly string[] EsperadaSegundaPagina = { "Mega", "Zeta" };
    private static readonly string[] EsperadoPorColumna = { "Alfa", "Beta" };

    [Fact]
    public void Ordenar_PorEmpresa_OrdenaLaListaEnteraAntesDePaginar()
    {
        using var db = TestDb.NuevoContexto();
        Anadir(db, "Zeta", "Alfa", "Mega", "Beta");
        using var vm = MainViewModelDePrueba.Crear(db);
        vm.TamanoPagina = 2;

        vm.Ordenar(nameof(Solicitud.Empresa), descendente: false);

        Assert.Equal(EsperadoAscendente, vm.Solicitudes.Select(s => s.Empresa));
    }

    [Fact]
    public void Ordenar_Descendente_PoneLasMayoresPrimero()
    {
        using var db = TestDb.NuevoContexto();
        Anadir(db, "Alfa", "Beta", "Mega", "Zeta");
        using var vm = MainViewModelDePrueba.Crear(db);
        vm.TamanoPagina = 2;

        vm.Ordenar(nameof(Solicitud.Empresa), descendente: true);

        Assert.Equal(EsperadoDescendente, vm.Solicitudes.Select(s => s.Empresa));
    }

    [Fact]
    public void Ordenar_SeMantieneAlCambiarDePagina()
    {
        using var db = TestDb.NuevoContexto();
        Anadir(db, "Zeta", "Alfa", "Mega", "Beta");
        using var vm = MainViewModelDePrueba.Crear(db);
        vm.TamanoPagina = 2;
        vm.Ordenar(nameof(Solicitud.Empresa), descendente: false);

        vm.IrAdelanteCommand.Execute(null);

        Assert.Equal(EsperadaSegundaPagina, vm.Solicitudes.Select(s => s.Empresa));
    }

    [Theory]
    [InlineData(nameof(Solicitud.Puesto))]
    [InlineData(nameof(Solicitud.FechaSolicitud))]
    [InlineData(nameof(Solicitud.FechaPrimeraRespuesta))]
    [InlineData(nameof(Solicitud.FechaEntrevista))]
    [InlineData(nameof(Solicitud.ProximoSeguimiento))]
    [InlineData(nameof(Solicitud.Interes))]
    [InlineData(nameof(Solicitud.Portal))]
    public void Ordenar_PorCadaColumna_OrdenaLaListaEntera(string campo)
    {
        using var db = TestDb.NuevoContexto();
        AnadirOrdenable(db, "Alfa", 1);
        AnadirOrdenable(db, "Beta", 2);
        AnadirOrdenable(db, "Mega", 3);
        using var vm = MainViewModelDePrueba.Crear(db);
        vm.TamanoPagina = 2;

        vm.Ordenar(campo, descendente: false);

        Assert.Equal(EsperadoPorColumna, vm.Solicitudes.Select(s => s.Empresa));
    }

    private static void AnadirOrdenable(AppDbContext db, string empresa, int valor)
    {
        var fecha = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Unspecified);
        db.Solicitudes.Add(new SolicitudBuilder()
            .ConEmpresa(empresa)
            .ConPuesto($"P{valor}")
            .ConPortal($"Portal{valor}")
            .ConFechaSolicitud(fecha.AddDays(valor))
            .ConFechaPrimeraRespuesta(fecha.AddDays(valor))
            .ConFechaEntrevista(fecha.AddDays(valor))
            .ConProximoSeguimiento(fecha.AddDays(valor))
            .ConInteres(valor)
            .Construir());
        db.SaveChanges();
    }

    private static void Anadir(AppDbContext db, params string[] empresas)
    {
        foreach (string empresa in empresas)
        {
            db.Solicitudes.Add(new SolicitudBuilder().ConEmpresa(empresa).ConPuesto("Dev").Construir());
        }

        db.SaveChanges();
    }
}
