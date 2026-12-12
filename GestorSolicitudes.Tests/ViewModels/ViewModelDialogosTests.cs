namespace GestorSolicitudes.Tests;

using System.IO;
using GestorSolicitudes.Data;
using GestorSolicitudes.Infrastructure;
using GestorSolicitudes.Models;
using GestorSolicitudes.ViewModels;
using Microsoft.EntityFrameworkCore;

public class ViewModelDialogosTests
{
    // ---------------- Comandos con diálogos ----------------
    [Fact]
    public void TryGuardar_GuardadoCorrecto_DevuelveTrueYCierraElPanel()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: new DialogoFalso());
        vm.NuevaCommand.Execute(null);
        vm.RellenarObligatorios("Globex", "Analista");

        Assert.True(vm.TryGuardar());
        Assert.Null(vm.Editor);
        Assert.Single(db.Solicitudes);
    }

    [Fact]
    public void TryGuardar_SinDatosObligatorios_DevuelveFalseYNoGuarda()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: new DialogoFalso());
        vm.NuevaCommand.Execute(null);
        vm.Editor!.Empresa = "Initech"; // falta el puesto

        Assert.False(vm.TryGuardar());
        Assert.NotNull(vm.Editor);
        Assert.Empty(db.Solicitudes);
    }

    [Fact]
    public void TryGuardar_DescripcionDeEventoDemasiadoLarga_DevuelveFalseYNoGuarda()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: new DialogoFalso());
        vm.NuevaCommand.Execute(null);
        vm.RellenarObligatorios("Globex", "Analista");
        vm.AnadirEventoCommand.Execute(null);
        vm.Editor!.EventosEdicion.Single().Descripcion =
            new string('x', Evento.LongitudMaximaDescripcion + 1);

        Assert.False(vm.TryGuardar());
        Assert.NotNull(vm.Editor);
        Assert.Empty(db.Solicitudes);
    }

    [Fact]
    public void TryGuardar_CuandoFallaLaBase_DevuelveFalseYNoCierraElPanel()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: new DialogoFalso());
        vm.NuevaCommand.Execute(null);
        vm.RellenarObligatorios("Umbrella", "Soporte");
        db.Database.ExecuteSqlRaw("DROP TABLE Solicitudes");

        Assert.False(vm.TryGuardar());
        Assert.NotNull(vm.Editor);
    }

    [Fact]
    public void TryGuardar_SinPanelAbierto_DevuelveFalse()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: new DialogoFalso());

        Assert.False(vm.TryGuardar());
    }

    [Fact]
    public void ResolverCambiosPendientes_SinEditor_DevuelveTrueYNoPregunta()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso();
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);

        Assert.True(vm.ResolverCambiosPendientes());
        Assert.Empty(dialogo.PreguntasGuardar);
    }

    [Fact]
    public void ResolverCambiosPendientes_SinCambios_DevuelveTrueYNoPregunta()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso();
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        vm.NuevaCommand.Execute(null);

        Assert.True(vm.ResolverCambiosPendientes());
        Assert.Empty(dialogo.PreguntasGuardar);
    }

    [Fact]
    public void ResolverCambiosPendientes_EntidadModificadaSinTocarElBuffer_PreguntaYDescarta()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso { RespuestaPreguntarGuardar = ResultadoGuardar.Descartar };
        var solicitud = new SolicitudBuilder().ConEmpresa("ACME").ConPuesto("Dev").Construir();
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        vm.SolicitudSeleccionada = solicitud;
        solicitud.ActualizarNotas("cambio fuera del búfer");
        Assert.False(vm.Editor!.HayCambios);

        Assert.True(vm.ResolverCambiosPendientes());

        Assert.Single(dialogo.PreguntasGuardar);
        Assert.False(db.ChangeTracker.HasChanges());
    }

    [Fact]
    public void ResolverCambiosPendientes_SoloMiraLaSolicitudAbierta()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso { RespuestaPreguntarGuardar = ResultadoGuardar.Cancelar };
        var abierta = new SolicitudBuilder().ConEmpresa("ACME").ConPuesto("Dev").Construir();
        var otra = new SolicitudBuilder().ConEmpresa("Globex").ConPuesto("Analista").Construir();
        db.Solicitudes.AddRange(abierta, otra);
        db.SaveChanges();
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        vm.SolicitudSeleccionada = abierta;
        otra.ActualizarNotas("cambio ajeno al panel abierto");

        Assert.True(vm.ResolverCambiosPendientes());
        Assert.Empty(dialogo.PreguntasGuardar);
    }

    [Fact]
    public void ResolverCambiosPendientes_Guardar_PersisteYCierraElPanel()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso { RespuestaPreguntarGuardar = ResultadoGuardar.Guardar };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        vm.NuevaCommand.Execute(null);
        vm.RellenarObligatorios("Globex", "Analista");

        Assert.True(vm.ResolverCambiosPendientes());
        Assert.Single(dialogo.PreguntasGuardar);
        Assert.Null(vm.Editor);
        Assert.Equal("Globex", Assert.Single(db.Solicitudes).Empresa);
    }

    [Fact]
    public void ResolverCambiosPendientes_GuardarConFallo_DevuelveFalseYNoCierraElPanel()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso { RespuestaPreguntarGuardar = ResultadoGuardar.Guardar };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        vm.NuevaCommand.Execute(null);
        vm.RellenarObligatorios("Umbrella", "Soporte");
        db.Database.ExecuteSqlRaw("DROP TABLE Solicitudes");

        Assert.False(vm.ResolverCambiosPendientes());
        Assert.NotNull(vm.Editor);
    }

    [Fact]
    public void ResolverCambiosPendientes_Descartar_DesenganchaLaEntidad()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso { RespuestaPreguntarGuardar = ResultadoGuardar.Descartar };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        var solicitud = new SolicitudBuilder()
            .ConEmpresa("ACME")
            .ConPuesto("Dev")
            .ConNombreOriginalCv("cv.pdf")
            .Construir();
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        vm.Recargar();
        vm.SolicitudSeleccionada = solicitud;
        vm.Editor!.NombreOriginalCv = "otro.pdf";

        Assert.True(vm.ResolverCambiosPendientes());
        Assert.Equal(EntityState.Detached, db.Entry(solicitud).State);
        Assert.Equal("cv.pdf", db.Solicitudes.AsNoTracking().Single().NombreOriginalCv);
    }

    [Theory]
    [InlineData(ResultadoGuardar.Guardar, true)]
    [InlineData(ResultadoGuardar.Descartar, true)]
    [InlineData(ResultadoGuardar.Cancelar, false)]
    public void CambiosPendientes_Resolver_DevuelveSiSePuedeContinuar(
        ResultadoGuardar respuesta,
        bool esperado)
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso { RespuestaPreguntarGuardar = respuesta };
        var pendientes = new CambiosPendientes(db, dialogo);
        var solicitud = new SolicitudBuilder().ConEmpresa("ACME").ConPuesto("Dev").Construir();
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        var editor = new SolicitudEdicionViewModel(solicitud, new Reloj(new RelojFijo(2026, 12, 9)));
        editor.Puesto = "Analista";
        bool guardado = false;

        Assert.Equal(esperado, pendientes.Resolver(editor, solicitud, () => guardado = true));

        Assert.Single(dialogo.PreguntasGuardar);
        Assert.Equal(respuesta == ResultadoGuardar.Guardar, guardado);
        Assert.Equal(respuesta == ResultadoGuardar.Descartar, db.Entry(solicitud).State == EntityState.Detached);
    }

    [Fact]
    public void TryGuardar_CuandoFallaLaBase_ElEditorConservaHayCambios()
    {
        string ruta = TestDb.NuevaRuta();
        using var db = new ContextoQueFallaUnaVez(ruta);
        db.Database.EnsureCreated();
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: new DialogoFalso());
        vm.NuevaCommand.Execute(null);
        vm.RellenarObligatorios("Umbrella", "Soporte");
        db.Fallar = true;

        Assert.False(vm.TryGuardar());
        Assert.True(vm.Editor!.HayCambios);

        Assert.True(vm.TryGuardar());
        Assert.Null(vm.Editor);
        Assert.Single(db.Solicitudes);
    }

    [Fact]
    public void SeleccionarOtraFila_TrasGuardadoFallido_PreguntaPorLosCambios()
    {
        string ruta = TestDb.NuevaRuta();
        using var db = new ContextoQueFallaUnaVez(ruta);
        db.Database.EnsureCreated();
        var dialogo = new DialogoFalso();
        var primera = new SolicitudBuilder().ConEmpresa("ACME").ConPuesto("Dev").Construir();
        var segunda = new SolicitudBuilder().ConEmpresa("Globex").ConPuesto("QA").Construir();
        db.Solicitudes.AddRange(primera, segunda);
        db.SaveChanges();
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        vm.SolicitudSeleccionada = primera;
        vm.Editor!.Puesto = "Dev senior";
        db.Fallar = true;

        Assert.False(vm.TryGuardar());
        vm.SolicitudSeleccionada = segunda;

        Assert.Single(dialogo.PreguntasGuardar);
        Assert.Same(primera, vm.SolicitudSeleccionada);
    }

    [Fact]
    public void ResolverCambiosPendientes_DescartarTrasGuardadoFallido_DejaElSeguimientoLimpio()
    {
        string ruta = TestDb.NuevaRuta();
        using var db = new ContextoQueFallaUnaVez(ruta);
        db.Database.EnsureCreated();
        var dialogo = new DialogoFalso { RespuestaPreguntarGuardar = ResultadoGuardar.Descartar };
        var solicitud = new SolicitudBuilder().ConEmpresa("ACME").ConPuesto("Dev").Construir();
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        vm.SolicitudSeleccionada = solicitud;
        vm.Editor!.Puesto = "Dev senior";
        db.Fallar = true;
        Assert.False(vm.TryGuardar());

        Assert.True(vm.ResolverCambiosPendientes());

        Assert.Equal(EntityState.Detached, db.Entry(solicitud).State);
        Assert.Equal("Dev", db.Solicitudes.Single().Puesto);
    }

    [Fact]
    public void DescartarUnaFilaNuevaTrasGuardadoFallido_NoDejaFilasFantasmaAlGuardarOtra()
    {
        string ruta = TestDb.NuevaRuta();
        using var db = new ContextoQueFallaUnaVez(ruta);
        db.Database.EnsureCreated();
        var dialogo = new DialogoFalso { RespuestaPreguntarGuardar = ResultadoGuardar.Descartar };
        var existente = new SolicitudBuilder().ConEmpresa("ACME").ConPuesto("Dev").Construir();
        db.Solicitudes.Add(existente);
        db.SaveChanges();
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        vm.NuevaCommand.Execute(null);
        vm.RellenarObligatorios("Globex", "QA");
        db.Fallar = true;
        Assert.False(vm.TryGuardar());

        vm.SolicitudSeleccionada = existente;
        vm.Editor!.Puesto = "Dev senior";
        Assert.True(vm.TryGuardar());

        Assert.Equal(1, db.Solicitudes.Count());
        Assert.Equal("Dev senior", db.Solicitudes.Single().Puesto);
    }

    [Fact]
    public void DescartarTrasGuardadoFallido_NoDejaHitosNiDocumentosFantasma()
    {
        string ruta = TestDb.NuevaRuta();
        using var db = new ContextoQueFallaUnaVez(ruta);
        db.Database.EnsureCreated();
        var dialogo = new DialogoFalso { RespuestaPreguntarGuardar = ResultadoGuardar.Descartar };
        var primera = new SolicitudBuilder().ConEmpresa("ACME").ConPuesto("Dev").Construir();
        var segunda = new SolicitudBuilder().ConEmpresa("Globex").ConPuesto("QA").Construir();
        db.Solicitudes.AddRange(primera, segunda);
        db.SaveChanges();
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        vm.Recargar();
        vm.SolicitudSeleccionada = primera;
        vm.AnadirEventoCommand.Execute(null);
        vm.Editor!.CvContenido = [1, 2, 3];
        vm.Editor.NombreOriginalCv = "cv.pdf";
        db.Fallar = true;
        Assert.False(vm.TryGuardar());

        vm.SolicitudSeleccionada = segunda;
        vm.Editor!.Puesto = "QA senior";
        Assert.True(vm.TryGuardar());

        Assert.Empty(db.Eventos);
        Assert.Empty(db.Set<DocumentosSolicitud>());
        Assert.Equal("Dev", db.Solicitudes.AsNoTracking().Single(s => s.Empresa == "ACME").Puesto);
    }

    [Fact]
    public void ResolverCambiosPendientes_Cancelar_DevuelveFalseYNoTocaNada()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso { RespuestaPreguntarGuardar = ResultadoGuardar.Cancelar };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        var solicitud = new SolicitudBuilder().ConEmpresa("ACME").ConPuesto("Dev").Construir();
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        vm.Recargar();
        vm.SolicitudSeleccionada = solicitud;
        vm.Editor!.Empresa = "SinGuardar";

        Assert.False(vm.ResolverCambiosPendientes());
        Assert.NotNull(vm.Editor);
        Assert.Equal("ACME", db.Solicitudes.Single().Empresa);
    }

    private static (MainViewModel Vm, DialogoFalso Dialogo, Solicitud Primera, Solicitud Segunda) DosFilas(
        AppDbContext db,
        ResultadoGuardar respuesta = ResultadoGuardar.Cancelar)
    {
        var dialogo = new DialogoFalso { RespuestaPreguntarGuardar = respuesta };
        var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        var primera = new SolicitudBuilder().ConEmpresa("ACME").ConPuesto("Dev").Construir();
        var segunda = new SolicitudBuilder().ConEmpresa("Globex").ConPuesto("QA").Construir();
        db.Solicitudes.AddRange(primera, segunda);
        db.SaveChanges();
        vm.Recargar();
        vm.SolicitudSeleccionada = primera;
        vm.Editor!.Empresa = "Sin guardar";
        return (vm, dialogo, primera, segunda);
    }

    [Fact]
    public void SeleccionarOtraFila_SinCambios_NoPreguntaYAbreLaNueva()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso();
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        var primera = new SolicitudBuilder().ConEmpresa("ACME").ConPuesto("Dev").Construir();
        var segunda = new SolicitudBuilder().ConEmpresa("Globex").ConPuesto("QA").Construir();
        db.Solicitudes.AddRange(primera, segunda);
        db.SaveChanges();
        vm.Recargar();
        vm.SolicitudSeleccionada = primera;

        vm.SolicitudSeleccionada = segunda;

        Assert.Empty(dialogo.PreguntasGuardar);
        Assert.Equal("Globex", vm.Editor!.Empresa);
    }

    [Fact]
    public void SeleccionarOtraFila_ConCambiosYGuardar_GuardaYDejaAbiertaLaFilaPedida()
    {
        using var db = TestDb.NuevoContexto();
        var (vm, dialogo, primera, segunda) = DosFilas(db, ResultadoGuardar.Guardar);
        using (vm)
        {
            vm.SolicitudSeleccionada = segunda;

            Assert.Single(dialogo.PreguntasGuardar);
            Assert.Equal("Sin guardar", primera.Empresa);
            Assert.Equal(segunda.Id, vm.SolicitudSeleccionada?.Id);
            Assert.Equal("Globex", vm.Editor!.Empresa);
        }
    }

    [Fact]
    public void SeleccionarOtraFila_ConCambiosYCancelar_VuelveALaFilaAnteriorYConservaElBuffer()
    {
        using var db = TestDb.NuevoContexto();
        var (vm, dialogo, primera, segunda) = DosFilas(db);
        using (vm)
        {
            vm.SolicitudSeleccionada = segunda;

            Assert.Single(dialogo.PreguntasGuardar);
            Assert.Same(primera, vm.SolicitudSeleccionada);
            Assert.Equal("Sin guardar", vm.Editor!.Empresa);
            Assert.Equal("ACME", primera.Empresa);
        }
    }

    [Fact]
    public void SeleccionarOtraFila_ConCambiosYDescartar_AbreLaNuevaYSePuedeGuardar()
    {
        using var db = TestDb.NuevoContexto();
        var (vm, dialogo, primera, segunda) = DosFilas(db, ResultadoGuardar.Descartar);
        using (vm)
        {
            vm.SolicitudSeleccionada = segunda;

            // Descartar vacía el ChangeTracker: la fila nueva debe volver a quedar enganchada.
            Assert.Equal("Globex", vm.Editor!.Empresa);
            Assert.Equal(EntityState.Unchanged, db.Entry(segunda).State);
            Assert.Equal("ACME", primera.Empresa);

            vm.Editor.Puesto = "QA senior";
            Assert.True(vm.TryGuardar());
            Assert.Equal("QA senior", segunda.Puesto);
        }
    }

    [Fact]
    public void Nueva_ConCambiosYCancelar_ConservaLaCandidaturaAbierta()
    {
        using var db = TestDb.NuevoContexto();
        var (vm, dialogo, primera, _) = DosFilas(db);
        using (vm)
        {
            vm.NuevaCommand.Execute(null);

            Assert.Single(dialogo.PreguntasGuardar);
            Assert.Same(primera, vm.SolicitudSeleccionada);
            Assert.Equal("Sin guardar", vm.Editor!.Empresa);
            Assert.Equal("ACME", primera.Empresa);
        }
    }

    [Fact]
    public void Nueva_ConCambiosYGuardar_GuardaYAbreUnaCandidaturaVacia()
    {
        using var db = TestDb.NuevoContexto();
        var (vm, dialogo, primera, _) = DosFilas(db, ResultadoGuardar.Guardar);
        using (vm)
        {
            vm.NuevaCommand.Execute(null);

            Assert.Single(dialogo.PreguntasGuardar);
            Assert.Equal("Sin guardar", primera.Empresa);
            Assert.Null(vm.SolicitudSeleccionada);
            Assert.Equal(string.Empty, vm.Editor!.Empresa);
        }
    }

    [Fact]
    public void Duplicar_ConCambiosYCancelar_NoAbreLaCopia()
    {
        using var db = TestDb.NuevoContexto();
        var (vm, dialogo, primera, _) = DosFilas(db);
        using (vm)
        {
            vm.DuplicarCommand.Execute(null);

            Assert.Single(dialogo.PreguntasGuardar);
            Assert.Same(primera, vm.SolicitudSeleccionada);
            Assert.Equal("Sin guardar", vm.Editor!.Empresa);
            Assert.Null(vm.Editor.Notas);
        }
    }

    [Fact]
    public void Duplicar_ConCambiosYGuardar_GuardaYDuplica()
    {
        using var db = TestDb.NuevoContexto();
        var (vm, dialogo, primera, _) = DosFilas(db, ResultadoGuardar.Guardar);
        using (vm)
        {
            vm.DuplicarCommand.Execute(null);

            Assert.Single(dialogo.PreguntasGuardar);
            Assert.Equal("Sin guardar", primera.Empresa);
            Assert.Equal(3, db.Solicitudes.Count());
            Assert.NotNull(vm.Editor);
            Assert.Equal(
                "Sin guardar" + Localizacion.Texto("Duplicar.Sufijo"),
                vm.Editor!.Empresa);
            Assert.Contains("Duplicada", vm.Editor.Notas!);
        }
    }

    [Fact]
    public void Duplicar_ConCambiosYDescartar_DuplicaLaVersionGuardada()
    {
        using var db = TestDb.NuevoContexto();
        var (vm, dialogo, primera, _) = DosFilas(db, ResultadoGuardar.Descartar);
        using (vm)
        {
            vm.DuplicarCommand.Execute(null);

            Assert.Equal("ACME", primera.Empresa);
            Assert.Equal(
                "ACME" + Localizacion.Texto("Duplicar.Sufijo"),
                vm.Editor!.Empresa); // el buffer descartado no viaja a la copia
            Assert.Contains("Duplicada", vm.Editor.Notas!);
        }
    }

    [Fact]
    public void Guardar_SinEmpresaOPuesto_AvisaYSigueEditando()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso();
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        vm.NuevaCommand.Execute(null);
        vm.Editor!.Empresa = "ACME"; // falta el puesto

        vm.GuardarCommand.Execute(null);

        Assert.Single(dialogo.Avisos);
        Assert.NotNull(vm.Editor);
        Assert.Empty(db.Solicitudes);
    }

    [Fact]
    public void Guardar_LaValidacionLeeElEditor_NoLaEntidad()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso();
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        var solicitud = new SolicitudBuilder().ConEmpresa("ACME").ConPuesto("Dev").Construir();
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        vm.Recargar();
        vm.SolicitudSeleccionada = solicitud;
        vm.Editor!.Puesto = string.Empty; // la entidad conserva el puesto guardado

        vm.GuardarCommand.Execute(null);

        Assert.Single(dialogo.Avisos);
        Assert.Equal("Dev", db.Solicitudes.Single().Puesto);
    }

    [Fact]
    public void Guardar_ConTextoDemasiadoLargo_AvisaYNoGuarda()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso();
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        vm.NuevaCommand.Execute(null);
        vm.RellenarObligatorios("ACME", "Dev");
        vm.Editor!.Portal = new string('x', Solicitud.LongitudMaximaPortal + 1);

        vm.GuardarCommand.Execute(null);

        Assert.Single(dialogo.Avisos);
        Assert.NotNull(vm.Editor);
        Assert.Empty(db.Solicitudes);
    }

    [Fact]
    public void Guardar_ConSalarioMinimoMayorQueElMaximo_AvisaYNoGuarda()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso();
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        vm.NuevaCommand.Execute(null);
        vm.RellenarObligatorios("ACME", "Dev");
        vm.Editor!.SalarioMin = 45000;
        vm.Editor.SalarioMax = 30000;

        vm.GuardarCommand.Execute(null);

        Assert.Single(dialogo.Avisos);
        Assert.NotNull(vm.Editor);
        Assert.Empty(db.Solicitudes);
    }

    [Fact]
    public void Guardar_CuandoFallaLaBase_AvisaDeErrorYNoCierraElPanel()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso();
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        vm.NuevaCommand.Execute(null);
        vm.RellenarObligatorios("ACME", "Dev");
        db.Database.ExecuteSqlRaw("DROP TABLE Solicitudes"); // que SaveChanges falle dentro del try

        vm.GuardarCommand.Execute(null);

        Assert.Single(dialogo.Errores);
        Assert.NotNull(vm.Editor);
    }

    [Fact]
    public void Guardar_ReaperturaConfirmada_MuestraElCierreYRegistraElHito()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso { RespuestaConfirmar = true };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        DateTime fechaCierre = new(2026, 10, 10, 0, 0, 0, DateTimeKind.Unspecified);
        var solicitud = new SolicitudBuilder()
            .ConEmpresa("ACME")
            .ConPuesto("Dev")
            .ConEstado(EstadoSolicitud.OfertaRechazada)
            .ConMotivoRechazo(MotivoRechazo.Salario)
            .ConFechaSolicitud(new DateTime(2026, 10, 1, 0, 0, 0, DateTimeKind.Unspecified))
            .ConFechaCierre(fechaCierre)
            .Construir();
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        vm.Recargar();
        vm.SolicitudSeleccionada = solicitud;
        vm.Editor!.Estado = EstadoSolicitud.EntrevistaTecnica;
        vm.Editor.NotaReapertura = "Retomamos el proceso";

        vm.GuardarCommand.Execute(null);

        string confirmacion = Assert.Single(dialogo.Confirmaciones);
        Assert.Contains("Estado anterior: Oferta rechazada por mí", confirmacion);
        Assert.Contains($"Fecha de cierre: {fechaCierre.ToString("d", Localizacion.CulturaActual)}", confirmacion);
        Assert.Contains("Motivo de cierre: Salario / pretensión", confirmacion);
        Assert.Contains("Nuevo estado: Entrevista técnica", confirmacion);
        Assert.Contains("Nota: Retomamos el proceso", confirmacion);
        Assert.Equal(EstadoSolicitud.EntrevistaTecnica, solicitud.Estado);
        Assert.Null(solicitud.FechaCierre);
        Assert.Null(solicitud.MotivoRechazo);
        Assert.Equal(DateTime.Today, solicitud.FechaReapertura);
        Evento hito = Assert.Single(solicitud.Eventos);
        Assert.Equal(TipoEvento.Reapertura, hito.Tipo);
        Assert.Contains("Retomamos el proceso", hito.Descripcion);
        Assert.Null(vm.Editor);
    }

    [Fact]
    public void Guardar_ReaperturaCancelada_ConservaElCierreYLaEdicion()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso();
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        DateTime fechaCierre = new(2026, 10, 10, 0, 0, 0, DateTimeKind.Unspecified);
        var solicitud = new SolicitudBuilder()
            .ConEmpresa("ACME")
            .ConPuesto("Dev")
            .ConEstado(EstadoSolicitud.Rechazada)
            .ConMotivoRechazo(MotivoRechazo.Salario)
            .ConFechaSolicitud(new DateTime(2026, 10, 1, 0, 0, 0, DateTimeKind.Unspecified))
            .ConFechaCierre(fechaCierre)
            .Construir();
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        vm.Recargar();
        vm.SolicitudSeleccionada = solicitud;
        vm.Editor!.Estado = EstadoSolicitud.Enviada;
        vm.Editor.NotaReapertura = "Retomamos el proceso";

        vm.GuardarCommand.Execute(null);

        Assert.Single(dialogo.Confirmaciones);
        Assert.Equal(EstadoSolicitud.Rechazada, solicitud.Estado);
        Assert.Equal(fechaCierre, solicitud.FechaCierre);
        Assert.Equal(MotivoRechazo.Salario, solicitud.MotivoRechazo);
        Assert.False(solicitud.FueReabierta);
        Assert.NotNull(vm.Editor);
    }

    [Fact]
    public void Guardar_ReaperturaDesdeOfertaAceptada_UsaConfirmacionReforzada()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso { RespuestaConfirmar = true };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        var solicitud = new SolicitudBuilder()
            .ConEmpresa("ACME")
            .ConPuesto("Dev")
            .ConEstado(EstadoSolicitud.OfertaAceptada)
            .ConFechaCierre(null)
            .Construir();
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        vm.Recargar();
        vm.SolicitudSeleccionada = solicitud;
        vm.Editor!.Estado = EstadoSolicitud.Enviada;
        vm.Editor.NotaReapertura = "Retomamos el proceso";

        vm.GuardarCommand.Execute(null);

        string confirmacion = Assert.Single(dialogo.Confirmaciones);
        Assert.Contains("Habías aceptado esta oferta. ¿Seguro", confirmacion);
        Assert.Contains("Fecha de cierre: Sin fecha", confirmacion);
        Assert.Contains("Motivo de cierre: No aplica", confirmacion);
        Assert.Contains("Nota: Retomamos el proceso", confirmacion);
        Assert.Equal(EstadoSolicitud.Enviada, solicitud.Estado);
        Assert.Equal(TipoEvento.Reapertura, Assert.Single(solicitud.Eventos).Tipo);
    }

    [Fact]
    public void Guardar_ReaperturaASinRespuesta_AvisaYNoReabre()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso { RespuestaConfirmar = true };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        var solicitud = new SolicitudBuilder()
            .ConEmpresa("ACME")
            .ConPuesto("Dev")
            .ConEstado(EstadoSolicitud.Rechazada)
            .ConMotivoRechazo(MotivoRechazo.Salario)
            .Construir();
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        vm.Recargar();
        vm.SolicitudSeleccionada = solicitud;
        vm.Editor!.Estado = EstadoSolicitud.SinRespuesta;
        vm.Editor.NotaReapertura = "Retomamos el proceso";

        vm.GuardarCommand.Execute(null);

        Assert.Single(dialogo.Avisos);
        Assert.Empty(dialogo.Confirmaciones);
        Assert.Equal(EstadoSolicitud.Rechazada, solicitud.Estado);
        Assert.False(solicitud.FueReabierta);
        Assert.Contains(
            vm.Editor.GetErrors(nameof(vm.Editor.Estado)),
            error => error.ErrorMessage == Localizacion.Texto("Mensaje.ReaperturaSinRespuesta"));
    }

    [Fact]
    public void Guardar_ReaperturaSinNota_AvisaYNoReabre()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso { RespuestaConfirmar = true };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        var solicitud = new SolicitudBuilder()
            .ConEmpresa("ACME")
            .ConPuesto("Dev")
            .ConEstado(EstadoSolicitud.Rechazada)
            .ConMotivoRechazo(MotivoRechazo.Salario)
            .Construir();
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        vm.Recargar();
        vm.SolicitudSeleccionada = solicitud;
        vm.Editor!.Estado = EstadoSolicitud.EntrevistaTecnica;

        vm.GuardarCommand.Execute(null);

        Assert.Single(dialogo.Avisos);
        Assert.Empty(dialogo.Confirmaciones);
        Assert.Equal(EstadoSolicitud.Rechazada, solicitud.Estado);
        Assert.False(solicitud.FueReabierta);
        Assert.Contains(
            vm.Editor.GetErrors(nameof(vm.Editor.NotaReapertura)),
            error => error.ErrorMessage == Localizacion.Texto("Mensaje.NotaReaperturaObligatoria"));
    }

    [Fact]
    public void Guardar_OfertaAceptadaDesdeOtroCierre_AvisaYNoCierraElPanel()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso();
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        var solicitud = new SolicitudBuilder()
            .ConEmpresa("ACME")
            .ConPuesto("Dev")
            .ConEstado(EstadoSolicitud.Rechazada)
            .ConMotivoRechazo(MotivoRechazo.Salario)
            .Construir();
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        vm.Recargar();
        vm.SolicitudSeleccionada = solicitud;
        vm.Editor!.Estado = EstadoSolicitud.OfertaAceptada;

        vm.GuardarCommand.Execute(null);

        Assert.Single(dialogo.Avisos);
        Assert.Empty(dialogo.Confirmaciones);
        Assert.NotNull(vm.Editor);
        Assert.Equal(EstadoSolicitud.Rechazada, solicitud.Estado);
        Assert.Contains(
            vm.Editor.GetErrors(nameof(vm.Editor.Estado)),
            error => error.ErrorMessage == Localizacion.Texto("Mensaje.TransicionNoPermitida"));
    }

    [Fact]
    public void Guardar_ReaperturaQueFallaAlGuardar_ElReintentoNoLaRepite()
    {
        string ruta = TestDb.NuevaRuta();
        using var db = new ContextoQueFallaUnaVez(ruta);
        db.Database.EnsureCreated();
        var dialogo = new DialogoFalso { RespuestaConfirmar = true };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        DateTime fechaCierre = new(2026, 10, 10, 0, 0, 0, DateTimeKind.Unspecified);
        var solicitud = new SolicitudBuilder()
            .ConEmpresa("ACME")
            .ConPuesto("Dev")
            .ConFechaSolicitud(new DateTime(2026, 10, 1, 0, 0, 0, DateTimeKind.Unspecified))
            .ConEstado(EstadoSolicitud.Rechazada)
            .ConMotivoRechazo(MotivoRechazo.Salario)
            .ConFechaCierre(fechaCierre)
            .Construir();
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        vm.Recargar();
        vm.SolicitudSeleccionada = solicitud;
        vm.Editor!.Estado = EstadoSolicitud.EntrevistaTecnica;
        vm.Editor.NotaReapertura = "Retomamos el proceso";
        db.Fallar = true;

        vm.GuardarCommand.Execute(null);

        Assert.Single(dialogo.Errores);
        Assert.NotNull(vm.Editor);
        Assert.Equal(EstadoSolicitud.EntrevistaTecnica, solicitud.Estado);
        Assert.Null(solicitud.FechaCierre);

        vm.GuardarCommand.Execute(null);

        Assert.Single(dialogo.Errores);
        Assert.Single(dialogo.Confirmaciones);
        Assert.Null(vm.Editor);
        Assert.Equal(EstadoSolicitud.EntrevistaTecnica, solicitud.Estado);
        Assert.Null(solicitud.FechaCierre);
        Assert.Equal(DateTime.Today, solicitud.FechaPrimeraRespuesta);
        Assert.Equal(DateTime.Today.AddDays(7), solicitud.ProximoSeguimiento);
        Assert.Equal(TipoEvento.Reapertura, solicitud.Eventos[^1].Tipo);
    }

    [Fact]
    public void Guardar_CierreQueFallaAlGuardar_ElReintentoConservaLaFechaDeCierre()
    {
        string ruta = TestDb.NuevaRuta();
        using var db = new ContextoQueFallaUnaVez(ruta);
        db.Database.EnsureCreated();
        var dialogo = new DialogoFalso();
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        var solicitud = new SolicitudBuilder()
            .ConEmpresa("ACME")
            .ConPuesto("Dev")
            .ConEstado(EstadoSolicitud.Enviada)
            .Construir();
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        vm.Recargar();
        vm.SolicitudSeleccionada = solicitud;
        vm.Editor!.Estado = EstadoSolicitud.Rechazada;
        vm.Editor.MotivoRechazo = MotivoRechazo.Salario;
        db.Fallar = true;

        vm.GuardarCommand.Execute(null);

        Assert.Single(dialogo.Errores);
        Assert.NotNull(vm.Editor);

        vm.GuardarCommand.Execute(null);

        Assert.Null(vm.Editor);
        Assert.Equal(DateTime.Today, solicitud.FechaCierre);
        Assert.Equal(1, solicitud.Eventos.Count(evento => evento.Tipo == TipoEvento.Rechazo));
    }

    [Fact]
    public void Guardar_SalidaDeSinRespuestaQueFallaAlGuardar_ElReintentoConservaLaPrimeraRespuesta()
    {
        string ruta = TestDb.NuevaRuta();
        using var db = new ContextoQueFallaUnaVez(ruta);
        db.Database.EnsureCreated();
        var dialogo = new DialogoFalso();
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        var solicitud = new SolicitudBuilder()
            .ConEmpresa("ACME")
            .ConPuesto("Dev")
            .ConEstado(EstadoSolicitud.SinRespuesta)
            .Construir();
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        vm.Recargar();
        vm.SolicitudSeleccionada = solicitud;
        vm.Editor!.Estado = EstadoSolicitud.EnRevision;
        db.Fallar = true;

        vm.GuardarCommand.Execute(null);

        Assert.Single(dialogo.Errores);
        Assert.NotNull(vm.Editor);

        vm.GuardarCommand.Execute(null);

        Assert.Null(vm.Editor);
        Assert.Equal(DateTime.Today, solicitud.FechaPrimeraRespuesta);
        Assert.Equal(1, solicitud.Eventos.Count(evento => evento.Tipo == TipoEvento.Respuesta));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void Guardar_ReaperturaRespetaElSeguimientoEditado(int caso)
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso { RespuestaConfirmar = true };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        DateTime seguimientoOriginal = new(2026, 10, 5, 0, 0, 0, DateTimeKind.Unspecified);
        DateTime seguimientoEditado = new(2026, 10, 1, 0, 0, 0, DateTimeKind.Unspecified);
        var solicitud = new SolicitudBuilder()
            .ConEmpresa("Empresa R.12g")
            .ConPuesto("Puesto R.12g")
            .ConEstado(EstadoSolicitud.Rechazada)
            .ConMotivoRechazo(MotivoRechazo.Salario)
            .ConFechaSolicitud(new DateTime(2026, 9, 30, 0, 0, 0, DateTimeKind.Unspecified))
            .ConProximoSeguimiento(seguimientoOriginal)
            .Construir();
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        vm.Recargar();
        vm.SolicitudSeleccionada = solicitud;
        vm.Editor!.Estado = EstadoSolicitud.EntrevistaTecnica;
        vm.Editor.NotaReapertura = "Nota de reapertura R.12g";

        if (caso == 1)
        {
            vm.Editor.ProximoSeguimiento = seguimientoEditado;
        }
        else if (caso == 2)
        {
            vm.Editor.ProximoSeguimiento = null;
        }

        vm.GuardarCommand.Execute(null);

        DateTime esperado = caso == 1 ? seguimientoEditado : DateTime.Today.AddDays(7);
        Assert.Equal(esperado, solicitud.ProximoSeguimiento);
        Assert.Null(vm.Editor);
    }

    /// <summary>Contexto que falla la primera vez que se guarda, para probar el reintento.</summary>
    private sealed class ContextoQueFallaUnaVez(string ruta) : AppDbContext(ruta)
    {
        public bool Fallar { get; set; }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            if (this.Fallar)
            {
                this.Fallar = false;
                throw new InvalidOperationException("fallo simulado");
            }

            return base.SaveChanges(acceptAllChangesOnSuccess);
        }
    }

    [Fact]
    public void AdjuntarCv_LeeElFicheroYPoneElNombreOriginal()
    {
        using var db = TestDb.NuevoContexto();
        string origen = Path.Combine(TestDb.NuevaCarpeta(), "mi-cv.pdf");
        File.WriteAllText(origen, "cv");
        var dialogo = new DialogoFalso { FicheroElegido = origen };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        vm.NuevaCommand.Execute(null);

        vm.AdjuntarCvCommand.Execute(null);

        Assert.Equal(File.ReadAllBytes(origen), vm.Editor!.CvContenido);
        Assert.Equal("mi-cv.pdf", vm.Editor.NombreOriginalCv);
    }

    [Fact]
    public void AdjuntarCarta_LeeElFicheroYPoneElNombreOriginal()
    {
        using var db = TestDb.NuevoContexto();
        string origen = Path.Combine(TestDb.NuevaCarpeta(), "carta.docx");
        File.WriteAllText(origen, "carta");
        var dialogo = new DialogoFalso { FicheroElegido = origen };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        vm.NuevaCommand.Execute(null);

        vm.AdjuntarCartaCommand.Execute(null);

        Assert.Equal(File.ReadAllBytes(origen), vm.Editor!.CartaContenido);
        Assert.Equal("carta.docx", vm.Editor.NombreOriginalCarta);
    }

    [Fact]
    public void AdjuntarCv_CuandoSeCancela_NoCambiaNada()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso { FicheroElegido = null };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        vm.NuevaCommand.Execute(null);

        vm.AdjuntarCvCommand.Execute(null);

        Assert.Null(vm.Editor!.CvContenido);
        Assert.Null(vm.Editor.NombreOriginalCv);
    }

    [Fact]
    public void AdjuntarCv_CuandoNoSePuedeLeer_AvisaDeError()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso
        {
            FicheroElegido = Path.Combine(TestDb.NuevaCarpeta(), "no-existe.pdf"),
        };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        vm.NuevaCommand.Execute(null);

        vm.AdjuntarCvCommand.Execute(null);

        Assert.Contains(
            Localizacion.Texto("Mensaje.NoSePudoAdjuntar").Replace("{0}", string.Empty),
            Assert.Single(dialogo.Errores));
        Assert.Null(vm.Editor!.CvContenido);
    }

    [Fact]
    public void AdjuntarCarta_CuandoNoSePuedeLeer_AvisaDeError()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso
        {
            FicheroElegido = Path.Combine(TestDb.NuevaCarpeta(), "no-existe.docx"),
        };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        vm.NuevaCommand.Execute(null);

        vm.AdjuntarCartaCommand.Execute(null);

        Assert.Contains(
            Localizacion.Texto("Mensaje.NoSePudoAdjuntar").Replace("{0}", string.Empty),
            Assert.Single(dialogo.Errores));
        Assert.Null(vm.Editor!.CartaContenido);
    }

    [Fact]
    public void Eliminar_CuandoSeConfirma_BorraLaFila()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso { RespuestaConfirmar = true };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        var solicitud = new SolicitudBuilder()
            .ConEmpresa("ACME")
            .ConPuesto("Dev")
            .Construir();
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        vm.Recargar();
        vm.SolicitudSeleccionada = solicitud;

        vm.EliminarCommand.Execute(null);

        Assert.Empty(db.Solicitudes);
        Assert.Null(vm.Editor);
    }

    [Fact]
    public void Eliminar_CuandoElUsuarioNoConfirma_NoBorraNada()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso { RespuestaConfirmar = false };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        var solicitud = new SolicitudBuilder().ConEmpresa("ACME").ConPuesto("Dev").Construir();
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        vm.Recargar();
        vm.SolicitudSeleccionada = solicitud;

        vm.EliminarCommand.Execute(null);

        Assert.Single(dialogo.Confirmaciones);
        Assert.Equal(1, db.Solicitudes.Count());
        Assert.NotNull(vm.Editor);
    }

    [Fact]
    public void Eliminar_CuandoFallaLaBase_AvisaDeErrorYNoCierraElPanel()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso { RespuestaConfirmar = true };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        var solicitud = new SolicitudBuilder().ConEmpresa("ACME").ConPuesto("Dev").Construir();
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        vm.Recargar();
        vm.SolicitudSeleccionada = solicitud;
        db.Database.ExecuteSqlRaw("DROP TABLE Solicitudes");

        vm.EliminarCommand.Execute(null);

        Assert.Single(dialogo.Errores);
        Assert.NotNull(vm.Editor);
    }

    [Fact]
    public void Eliminar_SinFilaAbierta_NoPideConfirmacionNiBorra()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso { RespuestaConfirmar = true };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);

        vm.EliminarCommand.Execute(null);

        Assert.Empty(dialogo.Confirmaciones);
        Assert.Empty(db.Solicitudes);
    }

    [Fact]
    public void Eliminar_ConBorradorSinGuardar_NoPideConfirmacionNiBorra()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso { RespuestaConfirmar = true };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        vm.NuevaCommand.Execute(null);
        vm.RellenarObligatorios("ACME", "Dev");

        vm.EliminarCommand.Execute(null);

        Assert.Empty(dialogo.Confirmaciones);
        Assert.Empty(db.Solicitudes);
        Assert.NotNull(vm.Editor);
    }

    [Fact]
    public void ExportarCsv_ConDestinoEscribeEInforma()
    {
        using var db = TestDb.NuevoContexto();
        db.Solicitudes.Add(new SolicitudBuilder().ConEmpresa("ACME").ConPuesto("Dev").Construir());
        db.SaveChanges();
        var dialogo = new DialogoFalso
        {
            DestinoElegido = Path.Combine(TestDb.NuevaCarpeta(), "salida.csv"),
            SeparadorCsvElegido = ';',
        };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo, rutaPreferenciaCsv: RutaPreferenciaCsv());

        vm.ExportarCsvCommand.Execute(null);

        Assert.True(File.Exists(dialogo.DestinoElegido));
        Assert.Single(dialogo.Informes);
        Assert.Empty(dialogo.Errores);
    }

    [Fact]
    public void ExportarCsv_UsaElSeparadorElegidoYLoRecuerda()
    {
        using var db = TestDb.NuevoContexto();
        db.Solicitudes.Add(new SolicitudBuilder().ConEmpresa("ACME").ConPuesto("Dev").Construir());
        db.SaveChanges();
        string rutaPreferencia = RutaPreferenciaCsv();
        PreferenciaCsv.GuardarEn(rutaPreferencia, '\t');
        var dialogo = new DialogoFalso
        {
            DestinoElegido = Path.Combine(TestDb.NuevaCarpeta(), "salida.csv"),
            SeparadorCsvElegido = ',',
        };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo, rutaPreferenciaCsv: rutaPreferencia);

        vm.ExportarCsvCommand.Execute(null);

        Assert.Equal('\t', Assert.Single(dialogo.SeparadoresCsvPedidos));
        Assert.Contains(",", File.ReadAllLines(dialogo.DestinoElegido!)[0]);
        Assert.Equal(',', PreferenciaCsv.LeerDe(rutaPreferencia));
    }

    [Fact]
    public void ExportarCsv_CuandoSeCancelaElSeparador_NoPideDestinoNiEscribe()
    {
        using var db = TestDb.NuevoContexto();
        string rutaPreferencia = RutaPreferenciaCsv();
        var dialogo = new DialogoFalso { SeparadorCsvElegido = null };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo, rutaPreferenciaCsv: rutaPreferencia);

        vm.ExportarCsvCommand.Execute(null);

        Assert.Empty(dialogo.DestinosPedidos);
        Assert.Empty(dialogo.Informes);
        Assert.False(File.Exists(rutaPreferencia));
    }

    [Fact]
    public void ExportarCsv_CierraElMenuGuardar()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso { SeparadorCsvElegido = null };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo, rutaPreferenciaCsv: RutaPreferenciaCsv());
        vm.PanelGuardarAbierto = true;

        vm.ExportarCsvCommand.Execute(null);

        Assert.False(vm.PanelGuardarAbierto);
    }

    [Fact]
    public void ExportarCsv_CuandoSeCancela_NoEscribeNiInforma()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso { DestinoElegido = null, SeparadorCsvElegido = ';' };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo, rutaPreferenciaCsv: RutaPreferenciaCsv());

        vm.ExportarCsvCommand.Execute(null);

        Assert.Empty(dialogo.Informes);
        Assert.Empty(dialogo.Errores);
    }

    [Fact]
    public void ExportarCsv_CuandoNoSePuedeEscribir_AvisaDeError()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso
        {
            DestinoElegido = Path.Combine(TestDb.NuevaCarpeta(), "no", "existe", "salida.csv"),
            SeparadorCsvElegido = ';',
        };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo, rutaPreferenciaCsv: RutaPreferenciaCsv());

        vm.ExportarCsvCommand.Execute(null);

        Assert.Single(dialogo.Errores);
        Assert.Empty(dialogo.Informes);
    }

    private static string RutaPreferenciaCsv() => Path.Combine(TestDb.NuevaCarpeta(), "csv.txt");

    [Fact]
    public void AbrirEnlace_ConUrlLaAbreSinEspacios()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso();
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        vm.NuevaCommand.Execute(null);
        vm.Editor!.EnlaceOferta = "  https://ejemplo.com/oferta  ";

        vm.AbrirEnlaceCommand.Execute(null);

        Assert.Equal("https://ejemplo.com/oferta", Assert.Single(dialogo.EnlacesAbiertos));
    }

    [Fact]
    public void AbrirEnlace_SinUrlNoLlamaAlNavegador()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso();
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        vm.NuevaCommand.Execute(null);

        vm.AbrirEnlaceCommand.Execute(null);

        Assert.Empty(dialogo.EnlacesAbiertos);
    }

    [Fact]
    public void AbrirEnlace_SinEditor_NoLlamaAlNavegador()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso();
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);

        vm.AbrirEnlaceCommand.Execute(null);

        Assert.Empty(dialogo.EnlacesAbiertos);
        Assert.Empty(dialogo.Avisos);
    }

    [Fact]
    public void AbrirEnlace_CuandoFalla_AvisaPeroNoRevienta()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso { AbrirEnlaceLanza = true };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        vm.NuevaCommand.Execute(null);
        vm.Editor!.EnlaceOferta = "https://ejemplo.com";

        vm.AbrirEnlaceCommand.Execute(null);

        Assert.Single(dialogo.Avisos);
    }

    [Theory]
    [InlineData("mailto:alguien@example.com")]
    [InlineData("ejemplo.com")]
    [InlineData("https://usuario:clave@example.com")]
    public void AbrirEnlace_ConEnlaceQueNoEsWeb_AvisaYNoLoAbre(string enlace)
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso();
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        vm.NuevaCommand.Execute(null);
        vm.Editor!.EnlaceOferta = enlace;

        vm.AbrirEnlaceCommand.Execute(null);

        Assert.Single(dialogo.Avisos);
        Assert.Empty(dialogo.EnlacesAbiertos);
    }
}
