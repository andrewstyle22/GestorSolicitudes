namespace GestorSolicitudes.Tests;

using System.IO;
using GestorSolicitudes.Data;
using GestorSolicitudes.ViewModels;

public class ViewModelCopiaSeguridadTests
{
    [Fact]
    public void CopiaSeguridad_GuardaLaBaseConLasCandidaturas()
    {
        using var db = TestDb.NuevoContexto();
        db.Solicitudes.Add(new SolicitudBuilder().ConEmpresa("ACME").ConPuesto("Dev").Construir());
        db.SaveChanges();
        var dialogo = new DialogoFalso();
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        string destino = Path.Combine(TestDb.NuevaCarpeta(), "copia.db");
        dialogo.DestinoElegido = destino;

        vm.CopiaSeguridadCommand.Execute(null);

        Assert.True(File.Exists(destino));
        using var copia = new AppDbContext(destino);
        Assert.Equal("ACME", Assert.Single(copia.Solicitudes).Empresa);
        Assert.Single(dialogo.Informes);
        Assert.Empty(dialogo.Errores);
    }

    [Fact]
    public void CopiaSeguridad_SiElUsuarioCancela_NoEscribeNada()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso { DestinoElegido = null };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);

        vm.CopiaSeguridadCommand.Execute(null);

        Assert.Empty(dialogo.Informes);
        Assert.Empty(dialogo.Errores);
    }

    [Fact]
    public void CopiaSeguridad_CuandoNoSePuedeCopiar_AvisaDeError()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso { DestinoElegido = TestDb.NuevaCarpeta() };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);

        vm.CopiaSeguridadCommand.Execute(null);

        Assert.Single(dialogo.Errores);
        Assert.Empty(dialogo.Informes);
    }

    [Fact]
    public void CopiaSeguridad_ConCambiosSinGuardar_YCancelar_NoCopia()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso { RespuestaPreguntarGuardar = ResultadoGuardar.Cancelar };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        vm.NuevaCommand.Execute(null);
        vm.RellenarObligatorios("ACME", "Dev");
        string destino = Path.Combine(TestDb.NuevaCarpeta(), "copia.db");
        dialogo.DestinoElegido = destino;

        vm.CopiaSeguridadCommand.Execute(null);

        Assert.Single(dialogo.PreguntasGuardar);
        Assert.Empty(dialogo.DestinosPedidos);
        Assert.False(File.Exists(destino));
    }

    [Fact]
    public void CopiaSeguridad_CierraElMenuGuardar()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso { DestinoElegido = null };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        vm.PanelGuardarAbierto = true;

        vm.CopiaSeguridadCommand.Execute(null);

        Assert.False(vm.PanelGuardarAbierto);
    }
}
