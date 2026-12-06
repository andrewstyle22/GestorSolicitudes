namespace GestorSolicitudes.Tests;

using GestorSolicitudes.Data;
using GestorSolicitudes.Models;

public class ViewModelOrdenacionTests
{
    [Fact]
    public void Ordenar_PorEmpresa_OrdenaLaListaEnteraAntesDePaginar()
    {
        using var db = TestDb.NuevoContexto();
        Anadir(db, "Zeta", "Alfa", "Mega", "Beta");
        using var vm = MainViewModelDePrueba.Crear(db);
        vm.TamanoPagina = 2;

        vm.Ordenar(nameof(Solicitud.Empresa), descendente: false);

        Assert.Equal(new[] { "Alfa", "Beta" }, vm.Solicitudes.Select(s => s.Empresa));
    }

    [Fact]
    public void Ordenar_Descendente_PoneLasMayoresPrimero()
    {
        using var db = TestDb.NuevoContexto();
        Anadir(db, "Alfa", "Beta", "Mega", "Zeta");
        using var vm = MainViewModelDePrueba.Crear(db);
        vm.TamanoPagina = 2;

        vm.Ordenar(nameof(Solicitud.Empresa), descendente: true);

        Assert.Equal(new[] { "Zeta", "Mega" }, vm.Solicitudes.Select(s => s.Empresa));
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

        Assert.Equal(new[] { "Mega", "Zeta" }, vm.Solicitudes.Select(s => s.Empresa));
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
