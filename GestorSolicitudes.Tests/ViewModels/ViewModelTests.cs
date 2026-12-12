namespace GestorSolicitudes.Tests;

using System.Globalization;
using GestorSolicitudes.Helpers;
using GestorSolicitudes.Infrastructure;
using GestorSolicitudes.Models;
using GestorSolicitudes.ViewModels;
using Microsoft.EntityFrameworkCore;

public class ViewModelTests
{
    [Fact]
    public void Constructor_CargaListaVacia()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);

        Assert.Empty(vm.Solicitudes);
        Assert.Equal(0, vm.TotalSolicitudes);
        Assert.Null(vm.SolicitudSeleccionada);
        Assert.Equal("—", vm.TasaRespuesta);
        // El filtro por defecto es "Todos los estados"
        Assert.Null(vm.EstadoFiltroItem!.Valor);
        Assert.Equal(Localizacion.Texto("Filtro.TodosLosEstados"), vm.EstadoFiltroItem.Descripcion);
    }

    [Fact]
    public void Nueva_CreaBorradorParaHoyConEstadoEnviada()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);

        vm.NuevaCommand.Execute(null);

        Assert.NotNull(vm.Editor);
        Assert.Empty(vm.Solicitudes);
        Assert.Equal(DateTime.Today, vm.Editor!.FechaSolicitud);
        Assert.Equal(EstadoSolicitud.Enviada, vm.Editor.Estado);
    }

    [Fact]
    public void Nueva_YAnadirEvento_UsanElRelojInyectado()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db, reloj: new Reloj(new RelojFijo(2026, 3, 10)));

        vm.NuevaCommand.Execute(null);
        vm.AnadirEventoCommand.Execute(null);

        var hoy = new DateTime(2026, 3, 10, 0, 0, 0, DateTimeKind.Unspecified);
        Assert.Equal(hoy, vm.Editor!.FechaSolicitud);
        Assert.Equal(hoy, Assert.Single(vm.Editor.EventosEdicion).Fecha);
    }

    [Fact]
    public void TieneEdicion_SigueAlPanelDeDetalle()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);
        Assert.False(vm.TieneEdicion);

        vm.NuevaCommand.Execute(null);
        Assert.True(vm.TieneEdicion);

        vm.CancelarCommand.Execute(null);
        Assert.False(vm.TieneEdicion);
    }

    [Fact]
    public void RellenarObligatorios_AsignaEmpresaYPuesto()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);
        vm.NuevaCommand.Execute(null);

        vm.RellenarObligatorios("ACME", "Dev");

        Assert.Equal("ACME", vm.Editor!.Empresa);
        Assert.Equal("Dev", vm.Editor.Puesto);
    }

    [Fact]
    public void Guardar_NuevaCandidaturaValida_PersisteYCierraElPanel()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);

        vm.NuevaCommand.Execute(null);
        vm.RellenarObligatorios("ACME", "Desarrollador");
        vm.Editor!.ContactoNombre = "Jefa";
        vm.GuardarCommand.Execute(null);

        Assert.Equal(1, vm.TotalSolicitudes);
        Solicitud guardada = Assert.Single(vm.Solicitudes);
        Assert.Equal(1, guardada.Id);
        Assert.Equal("ACME", guardada.Empresa);
        Assert.Equal("Jefa", guardada.ContactoNombre);
        // Si el proceso sigue abierto, se propone el seguimiento a +7 días.
        Assert.Equal(DateTime.Today.AddDays(7), guardada.ProximoSeguimiento);
        Assert.Null(vm.Editor);
        Assert.Null(vm.SolicitudSeleccionada);
    }

    [Fact]
    public void Guardar_FilaExistenteSinSeguimiento_ProponeFecha()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);
        var solicitud = new SolicitudBuilder().ConEmpresa("ACME").ConPuesto("Dev").Construir();
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        vm.SolicitudSeleccionada = solicitud;

        vm.GuardarCommand.Execute(null);

        Assert.Equal(DateTime.Today.AddDays(7), db.Solicitudes.Single().ProximoSeguimiento);
    }

    [Fact]
    public void Guardar_FilaExistenteConSeguimiento_ConservaLaFecha()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);
        var seguimiento = DateTime.Today.AddDays(2);
        var solicitud = new SolicitudBuilder().ConEmpresa("ACME").ConPuesto("Dev").ConProximoSeguimiento(seguimiento).Construir();
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        vm.SolicitudSeleccionada = solicitud;

        vm.GuardarCommand.Execute(null);

        Assert.Equal(seguimiento, db.Solicitudes.Single().ProximoSeguimiento);
    }

    [Fact]
    public void Guardar_AñadeElHitoEnviadaAlHistorial()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);

        vm.NuevaCommand.Execute(null);
        vm.RellenarObligatorios("ACME", "Desarrollador");
        vm.GuardarCommand.Execute(null);

        Solicitud guardada = Assert.Single(vm.Solicitudes);
        // El historial no viene en la recarga: lo carga el panel al abrir la fila.
        db.Entry(guardada).Collection(s => s.Eventos).Load();
        Assert.NotEmpty(guardada.Eventos);
        Assert.Contains(guardada.Eventos, e => e.Tipo == TipoEvento.SolicitudEnviada);
    }

    [Fact]
    public void Duplicar_CopiaLoQueDescribeLaOfertaPeroNoElProceso()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso();
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);

        vm.NuevaCommand.Execute(null);
        vm.RellenarObligatorios("ACME", "Desarrollador");
        vm.Editor!.ContactoNombre = "Jefa";
        vm.Editor!.FechaSolicitud = DateTime.Today.AddDays(-20);
        vm.Editor.ProximoSeguimiento = DateTime.Today.AddDays(-5);
        vm.GuardarCommand.Execute(null);

        vm.SolicitudSeleccionada = Assert.Single(vm.Solicitudes);
        int candidaturaAnteriorId = vm.SolicitudSeleccionada.Id;
        vm.DuplicarCommand.Execute(null);

        string empresaDuplicada = "ACME" + Localizacion.Texto("Duplicar.Sufijo");
        Solicitud duplicadaGuardada = db.Solicitudes.Single(solicitud => solicitud.Id != candidaturaAnteriorId);
        Assert.Equal(candidaturaAnteriorId, duplicadaGuardada.SolicitudAnteriorId);
        Assert.Equal(empresaDuplicada, duplicadaGuardada.Empresa);
        Assert.Equal(Localizacion.Texto("Mensaje.DuplicadoHecho"), Assert.Single(dialogo.Informes));
        Assert.Empty(dialogo.Avisos);

        // Duplicar guarda la copia y deja el panel abierto en ella.
        Assert.NotNull(vm.Editor);
        Assert.Same(duplicadaGuardada, vm.SolicitudSeleccionada);
        Assert.Equal(empresaDuplicada, vm.Editor!.Empresa);
        Assert.Equal("Desarrollador", vm.Editor.Puesto);
        Assert.Equal(EstadoSolicitud.Enviada, vm.Editor.Estado);
        Assert.Equal(DateTime.Today, vm.Editor.FechaSolicitud);
        Assert.Null(vm.Editor.ContactoNombre); // el contacto no se copia
        Assert.Contains("Duplicada", vm.Editor.Notas!);
        // La fecha va en el formato corto del idioma activo, no fija en dd/MM/yyyy.
        Assert.Contains(
            DateTime.Today.AddDays(-20).ToString("d", Localizacion.CulturaActual),
            vm.Editor.Notas!);
    }

    [Fact]
    public void Duplicar_TrasEliminarLaCopia_NoAvisaDeCambiosEnElOriginal()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso { RespuestaConfirmar = true };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);

        vm.NuevaCommand.Execute(null);
        vm.RellenarObligatorios("ACME", "Desarrollador");
        vm.GuardarCommand.Execute(null);

        vm.SolicitudSeleccionada = Assert.Single(vm.Solicitudes);
        int originalId = vm.SolicitudSeleccionada.Id;
        vm.DuplicarCommand.Execute(null);
        vm.DuplicarCommand.Execute(null);
        vm.DuplicarCommand.Execute(null);
        vm.EliminarCommand.Execute(null);

        vm.SolicitudSeleccionada = vm.Solicitudes.Single(solicitud => solicitud.Id == originalId);
        Assert.False(vm.Editor!.HayCambios);
        Assert.False(
            db.ChangeTracker.HasChanges(),
            string.Join(
                "; ",
                db.ChangeTracker.Entries()
                    .Where(entrada => entrada.State != EntityState.Unchanged)
                    .Select(entrada => $"{entrada.Metadata.ClrType.Name}:{entrada.State}")));

        vm.DuplicarCommand.Execute(null);

        Assert.Empty(dialogo.PreguntasGuardar);
    }

    [Fact]
    public void Duplicar_SufijoRespetaLaLongitudMaximaDeLaEmpresa()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);

        string empresa = new('A', Solicitud.LongitudMaximaIdentificacion);
        string sufijo = Localizacion.Texto("Duplicar.Sufijo");
        vm.NuevaCommand.Execute(null);
        vm.RellenarObligatorios(empresa, "Desarrollador");
        vm.GuardarCommand.Execute(null);

        vm.SolicitudSeleccionada = Assert.Single(vm.Solicitudes);
        int originalId = vm.SolicitudSeleccionada.Id;
        vm.DuplicarCommand.Execute(null);

        Solicitud copia = db.Solicitudes.Single(solicitud => solicitud.Id != originalId);
        Assert.Equal(Solicitud.LongitudMaximaIdentificacion, copia.Empresa.Length);
        Assert.EndsWith(sufijo, copia.Empresa);
    }

    [Theory]
    [InlineData(EstadoSolicitud.Rechazada, MotivoRechazo.Salario)]
    [InlineData(EstadoSolicitud.Enviada, null)]
    public void Guardar_NuevaCandidaturaRepetida_AvisaSinImpedirElGuardado(
        EstadoSolicitud estado,
        MotivoRechazo? motivo)
    {
        using var db = TestDb.NuevoContexto();
        DateTime fechaAnterior = new(2026, 10, 10, 0, 0, 0, DateTimeKind.Unspecified);
        Solicitud anterior = new SolicitudBuilder()
            .ConEmpresa("ÁCME")
            .ConPuesto("Desarrollador")
            .ConFechaSolicitud(fechaAnterior)
            .ConEstado(estado)
            .ConMotivoRechazo(motivo)
            .Construir();
        db.Solicitudes.Add(anterior);
        db.SaveChanges();

        var dialogo = new DialogoFalso();
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        vm.NuevaCommand.Execute(null);
        vm.RellenarObligatorios("acme", "Desarrollador");
        vm.GuardarCommand.Execute(null);

        Assert.Equal(2, db.Solicitudes.Count());
        string aviso = Assert.Single(dialogo.Avisos);
        string motivoAviso = motivo is MotivoRechazo motivoRechazo
            ? string.Format(
                Localizacion.Texto("Mensaje.CandidaturaRepetidaMotivo"),
                EnumHelper.Descripcion(motivoRechazo))
            : string.Empty;
        Assert.Equal(
            string.Format(
                Localizacion.Texto("Mensaje.CandidaturaRepetida"),
                fechaAnterior.ToString("d", Localizacion.CulturaActual),
                EnumHelper.Descripcion(estado),
                motivoAviso),
            aviso);
        Assert.Null(vm.Editor);
    }

    [Theory]
    [InlineData("ACME", "Analista")]
    [InlineData("Otra empresa", "Desarrollador")]
    public void Guardar_NuevaCandidaturaDistinta_NoAvisaComoRepetida(string empresa, string puesto)
    {
        using var db = TestDb.NuevoContexto();
        db.Solicitudes.Add(new SolicitudBuilder()
            .ConEmpresa("ACME")
            .ConPuesto("Desarrollador")
            .Construir());
        db.SaveChanges();

        var dialogo = new DialogoFalso();
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        vm.NuevaCommand.Execute(null);
        vm.RellenarObligatorios(empresa, puesto);
        vm.GuardarCommand.Execute(null);

        Assert.Empty(dialogo.Avisos);
        Assert.Equal(2, db.Solicitudes.Count());
    }

    [Fact]
    public void Guardar_NuevaTrasDescartar_SigueAvisandoDeLaCandidaturaRepetida()
    {
        using var db = TestDb.NuevoContexto();
        db.Solicitudes.Add(new SolicitudBuilder().ConEmpresa("ACME").ConPuesto("Desarrollador").Construir());
        db.SaveChanges();
        var dialogo = new DialogoFalso { RespuestaPreguntarGuardar = ResultadoGuardar.Descartar };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        vm.SolicitudSeleccionada = vm.Solicitudes.Single();
        vm.Editor!.Puesto = "Otro puesto";

        // Descartar vacía el ChangeTracker sin recargar: el aviso no puede depender de Local.
        vm.NuevaCommand.Execute(null);
        vm.RellenarObligatorios("acme", "Desarrollador");
        vm.GuardarCommand.Execute(null);

        Assert.Single(dialogo.Avisos);
        Assert.Equal(2, db.Solicitudes.Count());
    }

    [Fact]
    public void Duplicar_TrasDescartar_AvisaDeDuplicadoHecho()
    {
        using var db = TestDb.NuevoContexto();
        db.Solicitudes.Add(new SolicitudBuilder().ConEmpresa("ACME").ConPuesto("Desarrollador").Construir());
        db.SaveChanges();
        var dialogo = new DialogoFalso { RespuestaPreguntarGuardar = ResultadoGuardar.Descartar };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        vm.SolicitudSeleccionada = vm.Solicitudes.Single();
        vm.Editor!.Puesto = "Otro puesto";

        vm.DuplicarCommand.Execute(null);

        Assert.Equal(Localizacion.Texto("Mensaje.DuplicadoHecho"), Assert.Single(dialogo.Informes));
        Assert.Empty(dialogo.Avisos);
        Assert.Equal(2, db.Solicitudes.Count());
    }

    [Fact]
    public void Guardar_NuevaTrasDescartarSinRepetidas_NoAvisa()
    {
        using var db = TestDb.NuevoContexto();
        db.Solicitudes.Add(new SolicitudBuilder().ConEmpresa("ACME").ConPuesto("Desarrollador").Construir());
        db.SaveChanges();
        var dialogo = new DialogoFalso { RespuestaPreguntarGuardar = ResultadoGuardar.Descartar };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        vm.SolicitudSeleccionada = vm.Solicitudes.Single();
        vm.Editor!.Puesto = "Otro puesto";

        vm.NuevaCommand.Execute(null);
        vm.RellenarObligatorios("Globex", "Analista");
        vm.GuardarCommand.Execute(null);

        Assert.Empty(dialogo.Avisos);
        Assert.Equal(2, db.Solicitudes.Count());
    }

    [Fact]
    public void Cancelar_BorradorSinGuardar_DescartaEdicion()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);

        vm.NuevaCommand.Execute(null);
        Assert.NotNull(vm.Editor);
        vm.CancelarCommand.Execute(null);

        Assert.Null(vm.Editor);
        Assert.Empty(vm.Solicitudes);
    }

    [Fact]
    public void SeleccionarUnaFila_AbreElPanelDeDetalle()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);
        db.Solicitudes.Add(new SolicitudBuilder().ConEmpresa("ACME").ConPuesto("Dev").Construir());
        db.SaveChanges();
        vm.Recargar();

        vm.SolicitudSeleccionada = Assert.Single(vm.Solicitudes);

        Assert.NotNull(vm.Editor);
        Assert.Equal("ACME", vm.Editor!.Empresa);
    }

    [Fact]
    public void SeleccionarLaMismaFilaOtraVez_NoPreguntaPorCambios()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso();
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        var solicitud = new SolicitudBuilder().ConEmpresa("ACME").ConPuesto("Dev").Construir();
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        vm.Recargar();
        vm.SolicitudSeleccionada = solicitud;

        // El DataGrid manda null al recargar; al volver a pedir la misma fila ya abierta no hay aviso.
        vm.SolicitudSeleccionada = null;
        vm.SolicitudSeleccionada = solicitud;

        Assert.Empty(dialogo.PreguntasGuardar);
        Assert.NotNull(vm.Editor);
    }

    [Fact]
    public void FiltroSoloAbiertas_ExcluyeLasCerradas()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);

        db.Solicitudes.Add(new SolicitudBuilder().ConEmpresa("Abierta").ConPuesto("A").Construir());
        db.Solicitudes.Add(new SolicitudBuilder().ConEmpresa("Cerrada").ConPuesto("B").ConEstado(EstadoSolicitud.Rechazada).Construir());
        db.SaveChanges();
        vm.Recargar();

        vm.SoloAbiertas = true;

        Assert.Single(vm.Solicitudes);
        Assert.Equal("Abierta", vm.Solicitudes[0].Empresa);
    }

    [Fact]
    public void FiltroSoloCerradas_ExcluyeLasAbiertas()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);

        db.Solicitudes.Add(new SolicitudBuilder().ConEmpresa("Abierta").ConPuesto("A").Construir());
        db.Solicitudes.Add(new SolicitudBuilder().ConEmpresa("Cerrada").ConPuesto("B").ConEstado(EstadoSolicitud.Rechazada).Construir());
        db.SaveChanges();
        vm.Recargar();

        vm.SoloCerradas = true;

        Assert.Single(vm.Solicitudes);
        Assert.Equal("Cerrada", vm.Solicitudes[0].Empresa);
    }

    [Fact]
    public void FiltroPorFechas_MuestraSoloElRangoInclusivo()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);

        db.Solicitudes.Add(new SolicitudBuilder().ConEmpresa("Antes").ConPuesto("A")
            .ConFechaSolicitud(DateTime.Today.AddDays(-10)).Construir());
        db.Solicitudes.Add(new SolicitudBuilder().ConEmpresa("Dentro").ConPuesto("B")
            .ConFechaSolicitud(DateTime.Today.AddDays(-5)).Construir());
        db.Solicitudes.Add(new SolicitudBuilder().ConEmpresa("Despues").ConPuesto("C")
            .ConFechaSolicitud(DateTime.Today.AddDays(1)).Construir());
        db.SaveChanges();

        vm.FechaDesde = DateTime.Today.AddDays(-5);
        vm.FechaHasta = DateTime.Today;
        vm.BuscarFechasCommand.Execute(null);

        Assert.Single(vm.Solicitudes);
        Assert.Equal("Dentro", vm.Solicitudes[0].Empresa);
    }

    [Fact]
    public void FiltroPorFechas_NoSeAplicaHastaPulsarBuscar()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);

        db.Solicitudes.Add(new SolicitudBuilder().ConEmpresa("Antes").ConPuesto("A")
            .ConFechaSolicitud(DateTime.Today.AddDays(-10)).Construir());
        db.Solicitudes.Add(new SolicitudBuilder().ConEmpresa("Hoy").ConPuesto("B").Construir());
        db.SaveChanges();
        vm.Recargar();

        vm.FechaDesde = DateTime.Today;
        vm.FechaHasta = DateTime.Today;

        Assert.Equal(2, vm.Solicitudes.Count);

        vm.BuscarFechasCommand.Execute(null);

        Assert.Single(vm.Solicitudes);
        Assert.Equal("Hoy", vm.Solicitudes[0].Empresa);
    }

    [Fact]
    public void LimpiarFechas_QuitaElRangoYConservaLosDemasFiltros()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);

        db.Solicitudes.Add(new SolicitudBuilder().ConEmpresa("Hoy").ConPuesto("A").Construir());
        db.Solicitudes.Add(new SolicitudBuilder().ConEmpresa("Antigua").ConPuesto("B")
            .ConFechaSolicitud(DateTime.Today.AddDays(-20)).Construir());
        db.SaveChanges();
        vm.Recargar();

        vm.SoloAbiertas = true;
        vm.FechaDesde = DateTime.Today;
        vm.FechaHasta = DateTime.Today;
        vm.BuscarFechasCommand.Execute(null);

        Assert.Single(vm.Solicitudes);

        vm.LimpiarFechasCommand.Execute(null);

        Assert.Equal(2, vm.Solicitudes.Count);
        Assert.Equal(DateTime.Today, vm.FechaDesde);
        Assert.Equal(DateTime.Today, vm.FechaHasta);
    }

    [Fact]
    public void DesdeHoyYHastaHoy_PonenLaFechaActual()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);

        vm.DesdeHoyCommand.Execute(null);
        vm.HastaHoyCommand.Execute(null);

        Assert.Equal(DateTime.Today, vm.FechaDesde);
        Assert.Equal(DateTime.Today, vm.FechaHasta);
    }

    [Fact]
    public void PanelEstadosAbierto_EmpiezaCerradoYAbreAlPedirlo()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);

        Assert.False(vm.PanelEstadosAbierto);

        vm.PanelEstadosAbierto = true;

        Assert.True(vm.PanelEstadosAbierto);
    }

    [Fact]
    public void Estadisticas_MidenLaBaseEnteraAunqueLaTablaEsteFiltrada()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);
        db.Solicitudes.Add(new SolicitudBuilder().ConEmpresa("Abierta").ConPuesto("A").Construir());
        db.Solicitudes.Add(new SolicitudBuilder().ConEmpresa("Cerrada").ConPuesto("B").ConEstado(EstadoSolicitud.Rechazada).Construir());
        db.SaveChanges();
        vm.Recargar();

        vm.SoloAbiertas = true;

        // El filtro recorta la tabla, no la cabecera.
        Assert.Single(vm.Solicitudes);
        Assert.Equal(2, vm.TotalSolicitudes);
        Assert.Equal(1, vm.ProcesosAbiertos);
    }

    [Fact]
    public void FiltroSeguimientoPendiente_MuestraSoloLosVencidosAbiertos()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);

        db.Solicitudes.Add(new SolicitudBuilder()
            .ConEmpresa("Vencida")
            .ConPuesto("A")
            .ConFechaSolicitud(DateTime.Today.AddDays(-10))
            .ConProximoSeguimiento(DateTime.Today.AddDays(-1))
            .Construir());
        db.Solicitudes.Add(new SolicitudBuilder()
            .ConEmpresa("Futura")
            .ConPuesto("B")
            .ConProximoSeguimiento(DateTime.Today.AddDays(3))
            .Construir());
        db.SaveChanges();
        vm.Recargar();

        vm.SoloConSeguimientoPendiente = true;

        Assert.Single(vm.Solicitudes);
        Assert.Equal("Vencida", vm.Solicitudes[0].Empresa);
    }

    [Fact]
    public void FiltroReabiertas_MuestraSoloLasQueSeReabrieron()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);

        Solicitud reabierta = new SolicitudBuilder()
            .ConEmpresa("Reabierta")
            .ConPuesto("A")
            .ConEstado(EstadoSolicitud.Rechazada)
            .ConFechaCierre(DateTime.Today.AddDays(-5))
            .Construir();
        reabierta.Reabrir(EstadoSolicitud.Enviada, "Retomamos el proceso");

        db.Solicitudes.Add(reabierta);
        db.Solicitudes.Add(new SolicitudBuilder().ConEmpresa("Normal").ConPuesto("B").Construir());
        db.SaveChanges();
        vm.Recargar();

        vm.SoloReabiertas = true;

        Assert.Single(vm.Solicitudes);
        Assert.Equal("Reabierta", vm.Solicitudes[0].Empresa);
    }

    [Fact]
    public void TextoBusqueda_IgnoraTildesYMayusculas()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);

        db.Solicitudes.Add(new SolicitudBuilder().ConEmpresa("Grupo Métricas").ConPuesto("Data").Construir());
        db.Solicitudes.Add(new SolicitudBuilder().ConEmpresa("Otra empresa").ConPuesto("Dev").Construir());
        db.SaveChanges();
        vm.Recargar();

        vm.TextoBusqueda = "metricas";

        Assert.Single(vm.Solicitudes);
        Assert.Equal("Grupo Métricas", vm.Solicitudes[0].Empresa);
    }

    [Fact]
    public void TextoBusqueda_EncuentraTecnologiaYPortalEnLaMismaPasada()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);
        db.Solicitudes.Add(new SolicitudBuilder()
            .ConEmpresa("ACME")
            .ConPuesto("Dev")
            .ConTecnologias("Kubernetes, C#")
            .ConPortal("InfoJobs")
            .Construir());
        db.Solicitudes.Add(new SolicitudBuilder().ConEmpresa("Otra").ConPuesto("Dev").Construir());
        db.SaveChanges();
        vm.Recargar();

        vm.TextoBusqueda = "kubernetes";
        Assert.Single(vm.Solicitudes);

        vm.TextoBusqueda = "infojobs";
        Assert.Single(vm.Solicitudes);
        Assert.Equal("ACME", vm.Solicitudes[0].Empresa);
    }

    [Fact]
    public void Recargar_NoTraeElHistorialYSeleccionarLaFilaSiLoCarga()
    {
        using var db = TestDb.NuevoContexto();
        var solicitud = new SolicitudBuilder().ConEmpresa("ACME").ConPuesto("Dev").Construir();
        solicitud.AgregarEvento(new Evento(DateTime.Today, TipoEvento.Nota, string.Empty));
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        using var vm = MainViewModelDePrueba.Crear(db);

        // Se olvida lo que había en memoria para que la consulta sea la única fuente.
        db.ChangeTracker.Clear();
        vm.Recargar();
        Assert.Empty(vm.Solicitudes[0].Eventos);

        vm.SolicitudSeleccionada = vm.Solicitudes[0];

        Assert.Single(vm.SolicitudSeleccionada!.Eventos);
    }

    [Fact]
    public void Recargar_ReponeLaFilaSeleccionadaSiSigueEnLaPagina()
    {
        using var db = TestDb.NuevoContexto();
        var solicitud = new SolicitudBuilder().ConEmpresa("ACME").ConPuesto("Dev").Construir();
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        using var vm = MainViewModelDePrueba.Crear(db);
        vm.Recargar();
        vm.SolicitudSeleccionada = vm.Solicitudes.Single();

        // El DataGrid escribe null al recibir una colección nueva; aquí se simula ese paso.
        vm.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(MainViewModel.Solicitudes))
            {
                vm.SolicitudSeleccionada = null;
            }
        };
        vm.Recargar();

        Assert.Same(vm.Solicitudes.Single(), vm.SolicitudSeleccionada);
        Assert.NotNull(vm.Editor); // el panel de detalle no se cierra al repaginar
    }

    [Fact]
    public void Recargar_RecalculaElSueloDelEmbudo()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);

        // Con la base vacía no hay suelo: se puede retroceder.
        Assert.True(vm.PuedeRetrocederPeriodo);

        db.Solicitudes.Add(new SolicitudBuilder().ConEmpresa("A").ConPuesto("P").ConFechaSolicitud(DateTime.Today).Construir());
        db.SaveChanges();
        vm.Recargar();

        // La única solicitud está en el periodo actual: no queda nada más atrás.
        Assert.False(vm.PuedeRetrocederPeriodo);
    }

    [Fact]
    public void LimpiarBusqueda_VaciaElTextoYRestauraLaListaCompleta()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);

        db.Solicitudes.Add(new SolicitudBuilder().ConEmpresa("Grupo Métricas").ConPuesto("Data").Construir());
        db.Solicitudes.Add(new SolicitudBuilder().ConEmpresa("Otra empresa").ConPuesto("Dev").Construir());
        db.SaveChanges();
        vm.Recargar();

        vm.TextoBusqueda = "metricas";
        Assert.Single(vm.Solicitudes);

        vm.LimpiarBusquedaCommand.Execute(null);

        Assert.Equal(string.Empty, vm.TextoBusqueda);
        Assert.Equal(2, vm.Solicitudes.Count);
    }

    [Fact]
    public void Estadisticas_CalculanTasaYMediaDeRespuesta()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);
        var baseFecha = new DateTime(2026, 1, 10, 0, 0, 0, DateTimeKind.Unspecified);

        db.Solicitudes.Add(new SolicitudBuilder()
            .ConEmpresa("A")
            .ConPuesto("P")
            .ConFechaSolicitud(baseFecha)
            .ConFechaPrimeraRespuesta(baseFecha.AddDays(3))
            .Construir());
        db.Solicitudes.Add(new SolicitudBuilder().ConEmpresa("B").ConPuesto("P").ConFechaSolicitud(baseFecha).Construir());
        db.SaveChanges();
        vm.Recargar();

        Assert.Equal(2, vm.TotalSolicitudes);
        Assert.Equal(2, vm.ProcesosAbiertos);
        Assert.Equal(0, vm.OfertasRecibidas);
        Assert.Equal(Porcentaje(0.5), vm.TasaRespuesta);
        Assert.Equal(DiasDeMedia(3), vm.MediaDiasRespuesta);
    }

    [Fact]
    public void Estadisticas_NoDependenDeLaCulturaDelHilo()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);
        var baseFecha = new DateTime(2026, 1, 10, 0, 0, 0, DateTimeKind.Unspecified);

        db.Solicitudes.Add(new SolicitudBuilder()
            .ConEmpresa("A")
            .ConPuesto("P")
            .ConFechaSolicitud(baseFecha)
            .ConFechaPrimeraRespuesta(baseFecha.AddDays(2))
            .Construir());
        db.Solicitudes.Add(new SolicitudBuilder()
            .ConEmpresa("B")
            .ConPuesto("P")
            .ConFechaSolicitud(baseFecha)
            .ConFechaPrimeraRespuesta(baseFecha.AddDays(5))
            .Construir());
        db.Solicitudes.Add(new SolicitudBuilder().ConEmpresa("C").ConPuesto("P").ConFechaSolicitud(baseFecha).Construir());
        db.SaveChanges();

        // En GitHub Actions el hilo corre con en-US (o invariable); si el ViewModel
        // formateara con la cultura del hilo daría "67%" y "3.5 días". Debe dar siempre es-ES.
        CultureInfo actual = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
        try
        {
            vm.Recargar();

            Assert.Equal(Porcentaje(2.0 / 3.0), vm.TasaRespuesta);
            Assert.Equal(DiasDeMedia(3.5), vm.MediaDiasRespuesta);
        }
        finally
        {
            CultureInfo.CurrentCulture = actual;
        }
    }

    [Fact]
    public void SeguimientosVencidosAhora_DevuelveSoloLasAbiertasVencidas()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);

        db.Solicitudes.Add(new SolicitudBuilder()
            .ConEmpresa("Vencida abierta")
            .ConPuesto("A")
            .ConFechaSolicitud(DateTime.Today.AddDays(-10))
            .ConProximoSeguimiento(DateTime.Today.AddDays(-1))
            .Construir());
        db.Solicitudes.Add(new SolicitudBuilder()
            .ConEmpresa("Cerrada vencida")
            .ConPuesto("B")
            .ConEstado(EstadoSolicitud.Rechazada)
            .ConFechaSolicitud(DateTime.Today.AddDays(-10))
            .ConProximoSeguimiento(DateTime.Today.AddDays(-2))
            .Construir());
        db.Solicitudes.Add(new SolicitudBuilder()
            .ConEmpresa("Abierta al día")
            .ConPuesto("C")
            .ConProximoSeguimiento(DateTime.Today.AddDays(5))
            .Construir());
        db.SaveChanges();
        vm.Recargar();

        List<SeguimientoVencido> vencidos = vm.SeguimientosVencidosAhora();

        Assert.Single(vencidos);
        Assert.Equal("Vencida abierta", vencidos[0].Empresa);
    }

    [Fact]
    public void VerCandidaturasDeEstaEmpresa_RellenaLaBusquedaConLaEmpresa()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);
        vm.NuevaCommand.Execute(null);
        vm.Editor!.Empresa = "ACME";

        vm.VerCandidaturasDeEstaEmpresaCommand.Execute(null);

        Assert.Equal("ACME", vm.TextoBusqueda);
    }

    [Fact]
    public void VerCandidaturasDeEstaEmpresa_SinEdicionOSinEmpresaNoTocaElFiltro()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);

        vm.VerCandidaturasDeEstaEmpresaCommand.Execute(null);
        Assert.Equal(string.Empty, vm.TextoBusqueda);

        vm.NuevaCommand.Execute(null);
        vm.VerCandidaturasDeEstaEmpresaCommand.Execute(null);
        Assert.Equal(string.Empty, vm.TextoBusqueda);
    }

    // ---------------- Salidas tempranas y recarga ----------------
    [Fact]
    public void Guardar_SinEdicionNoHaceNada()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);

        vm.GuardarCommand.Execute(null);

        Assert.Empty(vm.Solicitudes);
    }

    [Fact]
    public void Duplicar_SinEdicionNoHaceNada()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);

        vm.DuplicarCommand.Execute(null);

        Assert.Null(vm.Editor);
    }

    [Fact]
    public void Cancelar_SinEdicionNoHaceNada()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);

        vm.CancelarCommand.Execute(null);

        Assert.Null(vm.Editor);
    }

    [Fact]
    public void Cancelar_ConCandidaturaGuardada_DesenganchaYRecargaDesdeDisco()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);
        var solicitud = new SolicitudBuilder().ConEmpresa("ACME").ConPuesto("Dev").Construir();
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        vm.Recargar();
        vm.SolicitudSeleccionada = solicitud;
        vm.Editor!.Empresa = "SinGuardar";

        vm.CancelarCommand.Execute(null);

        Assert.Equal(EntityState.Detached, db.Entry(solicitud).State);
        Assert.Null(vm.Editor);
        Assert.Null(vm.SolicitudSeleccionada);
        Assert.Equal("ACME", Assert.Single(vm.Solicitudes).Empresa);
    }

    [Fact]
    public void Editor_NoTocaLaEntidadHastaGuardar_YCancelarConservaLaBase()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);
        DateTime fechaGuardada = new(2026, 1, 10, 0, 0, 0, DateTimeKind.Unspecified);
        var solicitud = new SolicitudBuilder()
            .ConEmpresa("ACME")
            .ConPuesto("Dev")
            .ConPortal("LinkedIn")
            .ConFechaSolicitud(fechaGuardada)
            .ConContactoNombre("Ana")
            .ConNombreOriginalCv("cv.pdf")
            .Construir();
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        vm.Recargar();
        vm.SolicitudSeleccionada = solicitud;

        vm.Editor!.Empresa = "Otra";
        vm.Editor.Puesto = "Otro";
        vm.Editor.Portal = "InfoJobs";
        vm.Editor.FechaSolicitud = new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Unspecified);
        vm.Editor.ContactoNombre = "Luis";
        vm.Editor.NombreOriginalCv = "otro.pdf";

        Assert.Equal("ACME", solicitud.Empresa);
        Assert.Equal("Dev", solicitud.Puesto);
        Assert.Equal("LinkedIn", solicitud.Portal);
        Assert.Equal(fechaGuardada, solicitud.FechaSolicitud);
        Assert.Equal("Ana", solicitud.ContactoNombre);
        Assert.Equal("cv.pdf", solicitud.NombreOriginalCv);

        vm.CancelarCommand.Execute(null);

        Assert.Equal("ACME", solicitud.Empresa);
        Assert.Equal("Dev", solicitud.Puesto);
        Assert.Equal("LinkedIn", solicitud.Portal);
        Assert.Equal(fechaGuardada, solicitud.FechaSolicitud);
        Assert.Equal("Ana", solicitud.ContactoNombre);
        Assert.Equal("cv.pdf", solicitud.NombreOriginalCv);

        Solicitud guardada = db.Solicitudes.AsNoTracking().Single();
        Assert.Equal("ACME", guardada.Empresa);
        Assert.Equal("Dev", guardada.Puesto);
        Assert.Equal("LinkedIn", guardada.Portal);
        Assert.Equal(fechaGuardada, guardada.FechaSolicitud);
        Assert.Equal("Ana", guardada.ContactoNombre);
        Assert.Equal("cv.pdf", guardada.NombreOriginalCv);
    }

    [Fact]
    public void TryEliminarSolicitud_BorraLaFilaYDevuelveTrue()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);
        var solicitud = new SolicitudBuilder().ConEmpresa("ACME").ConPuesto("Dev").Construir();
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();

        bool borrada = vm.TryEliminarSolicitud(solicitud, out Exception? error);

        Assert.True(borrada);
        Assert.Null(error);
        Assert.Empty(db.Solicitudes);
    }

    [Fact]
    public void TryEliminarSolicitud_CuandoFallaLaBase_DevuelveFalseYElError()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);
        var solicitud = new SolicitudBuilder().ConEmpresa("ACME").ConPuesto("Dev").Construir();
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        db.Database.ExecuteSqlRaw("DROP TABLE Solicitudes");

        bool borrada = vm.TryEliminarSolicitud(solicitud, out Exception? error);

        Assert.False(borrada);
        Assert.NotNull(error);
    }

    [Fact]
    public void Dispose_NoLanzaAunqueSeLlameDosVeces()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);

        Exception? excepcion = Record.Exception(() =>
        {
            vm.Dispose();
            vm.Dispose();
        });

        Assert.Null(excepcion);
    }

    [Fact]
    public void EstadoFiltro_FiltraPorUnEstadoConcreto()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);
        db.Solicitudes.Add(new SolicitudBuilder().ConEmpresa("Enviada").ConPuesto("A").ConEstado(EstadoSolicitud.Enviada).Construir());
        db.Solicitudes.Add(new SolicitudBuilder().ConEmpresa("Rechazada").ConPuesto("B").ConEstado(EstadoSolicitud.Rechazada).Construir());
        db.SaveChanges();
        vm.Recargar();

        EnumItem enviada = vm.EstadosFiltro.First(i => Equals(i.Valor, EstadoSolicitud.Enviada));
        vm.EstadoFiltroItem = enviada;

        Solicitud sola = Assert.Single(vm.Solicitudes);
        Assert.Equal("Enviada", sola.Empresa);
    }

    [Fact]
    public void Guardar_SinEditor_AvisaQueFaltanDatos()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso();
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        var solicitud = new SolicitudBuilder().ConEmpresa("ACME").ConPuesto("Dev").Construir();
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        vm.Recargar();
        vm.SolicitudSeleccionada = solicitud;
        vm.Editor = null;

        vm.GuardarCommand.Execute(null);

        Assert.Single(dialogo.Avisos);
    }

    [Fact]
    public void EstadoFiltro_EnNull_MuestraTodosLosEstados()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);
        db.Solicitudes.Add(new SolicitudBuilder().ConEmpresa("Enviada").ConPuesto("A").ConEstado(EstadoSolicitud.Enviada).Construir());
        db.Solicitudes.Add(new SolicitudBuilder().ConEmpresa("Rechazada").ConPuesto("B").ConEstado(EstadoSolicitud.Rechazada).Construir());
        db.SaveChanges();
        vm.Recargar();
        vm.EstadoFiltroItem = vm.EstadosFiltro.First(i => Equals(i.Valor, EstadoSolicitud.Enviada));
        Assert.Single(vm.Solicitudes);

        vm.EstadoFiltroItem = null;

        Assert.Equal(2, vm.Solicitudes.Count);
    }

    // Mismo formato que la cabecera, con la cultura del idioma activo: los tests comparan el
    // número formateado, no el texto traducido congelado.
    private static string Porcentaje(double valor) => valor.ToString("P0", Localizacion.CulturaActual);

    private static string DiasDeMedia(double dias) =>
        $"{dias.ToString("0.#", Localizacion.CulturaActual)} {Localizacion.Texto("Metrica.Dias")}";

    [Fact]
    public void AnadirEvento_SinEditorNoHaceNada()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);

        vm.AnadirEventoCommand.Execute(null);

        Assert.Null(vm.Editor);
        Assert.Empty(vm.Solicitudes);
    }

    [Fact]
    public void AdjuntarCv_SinPanelAbiertoNoHaceNada()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);

        vm.AdjuntarCvCommand.Execute(null);

        Assert.Null(vm.Editor);
        Assert.Empty(vm.Solicitudes);
    }

    [Fact]
    public void AdjuntarCarta_SinPanelAbiertoNoHaceNada()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);

        vm.AdjuntarCartaCommand.Execute(null);

        Assert.Null(vm.Editor);
        Assert.Empty(vm.Solicitudes);
    }
}
