namespace GestorSolicitudes.Tests;

using System.IO;
using GestorSolicitudes.Data;
using GestorSolicitudes.Infrastructure;
using GestorSolicitudes.Models;
using GestorSolicitudes.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

public class ViewModelAdjuntosTests
{
    // ---------------- Comandos del panel de detalle ----------------
    [Fact]
    public void AnadirEvento_AnadeUnaNotaAlEditorSinTocarLaEntidad()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);
        var solicitud = new SolicitudBuilder().ConEmpresa("ACME").ConPuesto("Dev").Construir();
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        vm.Recargar();
        vm.SolicitudSeleccionada = solicitud;

        vm.AnadirEventoCommand.Execute(null);

        EventoViewModel nota = Assert.Single(vm.Editor!.EventosEdicion);
        Assert.Equal(TipoEvento.Nota, nota.Tipo);
        Assert.Equal(DateTime.Today, nota.Fecha);
        Assert.Empty(solicitud.Eventos);
        Assert.Equal(EntityState.Unchanged, db.Entry(solicitud).State);
    }

    [Fact]
    public void Cancelar_DescartaElHistorialDeLaVista()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);
        var solicitud = new SolicitudBuilder().ConEmpresa("ACME").ConPuesto("Dev").Construir();
        solicitud.AgregarEvento(new Evento(DateTime.Today, TipoEvento.Nota, string.Empty));
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        vm.Recargar();
        vm.SolicitudSeleccionada = solicitud;
        Assert.Single(vm.Editor!.EventosEdicion);

        vm.CancelarCommand.Execute(null);

        Assert.Null(vm.Editor);
    }

    [Fact]
    public void EliminarEvento_SinEdicionNoHaceNada()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);

        vm.EliminarEventoCommand.Execute(new EventoViewModel());

        Assert.Empty(vm.Solicitudes);
    }

    [Fact]
    public void EliminarEvento_QuitaDeLaListaYRecuerdaElPersistidoParaBorrar()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso { RespuestaConfirmar = true };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        var solicitud = new SolicitudBuilder().ConEmpresa("ACME").ConPuesto("Dev").Construir();
        solicitud.AgregarEvento(new Evento(DateTime.Today.AddDays(-1), TipoEvento.SolicitudEnviada, string.Empty));
        solicitud.AgregarEvento(new Evento(DateTime.Today, TipoEvento.Nota, string.Empty));
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        vm.Recargar();
        vm.SolicitudSeleccionada = solicitud;

        // La vista recibe una copia editable de cada evento, no la entidad del POCO.
        Evento persistido = solicitud.Eventos.First(e => e.Id != 0);
        EventoViewModel copia = vm.Editor!.EventosEdicion.Single(e => e.Tipo == persistido.Tipo);
        Assert.Equal(persistido.Fecha, copia.Fecha);

        vm.EliminarEventoCommand.Execute(copia);

        Assert.DoesNotContain(copia, vm.Editor.EventosEdicion);
        Assert.Contains(persistido, vm.Editor.EventosEliminados);
        Assert.Contains(persistido, solicitud.Eventos);
        Assert.Equal(EntityState.Unchanged, db.Entry(persistido).State);
        Assert.Single(dialogo.Confirmaciones);
    }

    [Fact]
    public void EliminarEvento_CancelarConfirmacion_ConservaElHito()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso { RespuestaConfirmar = false };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        var solicitud = new SolicitudBuilder().ConEmpresa("ACME").ConPuesto("Dev").Construir();
        solicitud.AgregarEvento(new Evento(DateTime.Today, TipoEvento.Nota, "No borrar"));
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        vm.Recargar();
        vm.SolicitudSeleccionada = solicitud;
        EventoViewModel copia = Assert.Single(vm.Editor!.EventosEdicion);

        vm.EliminarEventoCommand.Execute(copia);

        Assert.Contains(copia, vm.Editor.EventosEdicion);
        Assert.Empty(vm.Editor.EventosEliminados);
        Assert.Single(dialogo.Confirmaciones);
    }

    [Fact]
    public void EliminarEvento_SinGuardarTodavia_NoRecuerdaNadaParaLaBase()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);
        var solicitud = new SolicitudBuilder().ConEmpresa("ACME").ConPuesto("Dev").Construir();
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        vm.Recargar();
        vm.SolicitudSeleccionada = solicitud;
        vm.AnadirEventoCommand.Execute(null);
        EventoViewModel nota = Assert.Single(vm.Editor!.EventosEdicion);

        vm.EliminarEventoCommand.Execute(nota);

        Assert.Empty(vm.Editor.EventosEdicion);
        Assert.Empty(vm.Editor.EventosEliminados);
    }

    [Fact]
    public void Guardar_ConUnEventoQuitadoYOtroAnadido_DejaSoloElNuevoEnLaBase()
    {
        using var db = TestDb.NuevoContexto(out string ruta);
        var dialogo = new DialogoFalso { RespuestaConfirmar = true };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        var solicitud = new SolicitudBuilder().ConEmpresa("ACME").ConPuesto("Dev").Construir();
        solicitud.AgregarEvento(new Evento(
            new DateTime(2026, 1, 10, 0, 0, 0, DateTimeKind.Unspecified),
            TipoEvento.SolicitudEnviada,
            "A"));
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        vm.Recargar();
        vm.SolicitudSeleccionada = solicitud;

        vm.EliminarEventoCommand.Execute(vm.Editor!.EventosEdicion.Single(e => e.Descripcion == "A"));
        vm.AnadirEventoCommand.Execute(null);
        EventoViewModel nueva = Assert.Single(vm.Editor.EventosEdicion);
        nueva.Tipo = TipoEvento.Oferta;
        nueva.Descripcion = "N";

        vm.GuardarCommand.Execute(null);

        using var otro = new AppDbContext(ruta);
        Evento guardado = Assert.Single(otro.Solicitudes.Include(s => s.Eventos).Single().Eventos);
        Assert.Equal("N", guardado.Descripcion);
        Assert.Equal(TipoEvento.Oferta, guardado.Tipo);
    }

    [Fact]
    public void Guardar_ConUnEventoModificado_ActualizaLaEntidadGuardada()
    {
        using var db = TestDb.NuevoContexto(out string ruta);
        using var vm = MainViewModelDePrueba.Crear(db);
        var solicitud = new SolicitudBuilder().ConEmpresa("ACME").ConPuesto("Dev").Construir();
        solicitud.AgregarEvento(new Evento(
            new DateTime(2026, 1, 10, 0, 0, 0, DateTimeKind.Unspecified),
            TipoEvento.SolicitudEnviada,
            "A"));
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        vm.Recargar();
        vm.SolicitudSeleccionada = solicitud;

        EventoViewModel edicion = Assert.Single(vm.Editor!.EventosEdicion);
        edicion.Descripcion = "A editada";

        vm.GuardarCommand.Execute(null);

        using var otro = new AppDbContext(ruta);
        Assert.Equal("A editada", Assert.Single(otro.Eventos).Descripcion);
    }

    [Fact]
    public void Guardar_ConUnEventoNuevoInsertadoAntesDelExistente_NoPisaElExistente()
    {
        using var db = TestDb.NuevoContexto(out string ruta);
        using var vm = MainViewModelDePrueba.Crear(db);
        var solicitud = new SolicitudBuilder().ConEmpresa("ACME").ConPuesto("Dev").Construir();
        solicitud.AgregarEvento(new Evento(
            new DateTime(2026, 1, 10, 0, 0, 0, DateTimeKind.Unspecified),
            TipoEvento.SolicitudEnviada,
            "A"));
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        vm.Recargar();
        vm.SolicitudSeleccionada = solicitud;

        // Un evento nuevo (sin Original) nunca se empareja por posición con uno existente.
        vm.Editor!.EventosEdicion.Insert(0, new EventoViewModel
        {
            Fecha = new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Unspecified),
            Tipo = TipoEvento.Llamada,
            Descripcion = "N",
        });

        vm.GuardarCommand.Execute(null);

        using var otro = new AppDbContext(ruta);
        Solicitud recargada = otro.Solicitudes.Include(s => s.Eventos).Single();
        Assert.Equal(2, recargada.Eventos.Count);
        Evento existente = recargada.Eventos.Single(e => e.Descripcion == "A");
        Assert.Equal(new DateTime(2026, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), existente.Fecha);
        Assert.Equal(TipoEvento.SolicitudEnviada, existente.Tipo);
        Assert.Contains(
            recargada.Eventos,
            e => e.Descripcion == "N" && e.Tipo == TipoEvento.Llamada && e.Id != existente.Id);
    }

    [Fact]
    public void AdjuntarCv_YGuardar_PersisteElNombreSinRuta()
    {
        using var db = TestDb.NuevoContexto();
        string origen = Path.Combine(TestDb.NuevaCarpeta(), "mi-cv.pdf");
        File.WriteAllText(origen, "cv");
        var dialogo = new DialogoFalso { FicheroElegido = origen };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        vm.NuevaCommand.Execute(null);
        vm.RellenarObligatorios("ACME", "Dev");

        vm.AdjuntarCvCommand.Execute(null);

        Assert.Equal(File.ReadAllBytes(origen), vm.Editor!.CvContenido);
        Assert.Equal("mi-cv.pdf", vm.Editor.NombreOriginalCv);

        vm.GuardarCommand.Execute(null);

        Assert.Equal("mi-cv.pdf", db.Solicitudes.Single().NombreOriginalCv);
    }

    [Fact]
    public void AdjuntarCv_ConDosMegasExactos_SeAdjunta()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso { FicheroElegido = CrearFicheroDeBytes(AdjuntosHelper.TamanoMaximoBytes) };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        vm.NuevaCommand.Execute(null);

        vm.AdjuntarCvCommand.Execute(null);

        Assert.Equal(AdjuntosHelper.TamanoMaximoBytes, vm.Editor!.CvContenido!.Length);
        Assert.Empty(dialogo.Avisos);
    }

    [Fact]
    public void AdjuntarCv_ConUnByteDeMas_AvisaYNoAdjunta()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso { FicheroElegido = CrearFicheroDeBytes(AdjuntosHelper.TamanoMaximoBytes + 1) };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        vm.NuevaCommand.Execute(null);

        vm.AdjuntarCvCommand.Execute(null);

        Assert.Null(vm.Editor!.CvContenido);
        Assert.Null(vm.Editor.NombreOriginalCv);
        Assert.Equal(Localizacion.Texto("Mensaje.AdjuntoDemasiadoGrande"), Assert.Single(dialogo.Avisos));
    }

    [Fact]
    public void AdjuntarCarta_ConDosMegasExactos_SeAdjunta()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso { FicheroElegido = CrearFicheroDeBytes(AdjuntosHelper.TamanoMaximoBytes) };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        vm.NuevaCommand.Execute(null);

        vm.AdjuntarCartaCommand.Execute(null);

        Assert.Equal(AdjuntosHelper.TamanoMaximoBytes, vm.Editor!.CartaContenido!.Length);
        Assert.Empty(dialogo.Avisos);
    }

    [Fact]
    public void AdjuntarCarta_ConUnByteDeMas_AvisaYNoAdjunta()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso { FicheroElegido = CrearFicheroDeBytes(AdjuntosHelper.TamanoMaximoBytes + 1) };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        vm.NuevaCommand.Execute(null);

        vm.AdjuntarCartaCommand.Execute(null);

        Assert.Null(vm.Editor!.CartaContenido);
        Assert.Null(vm.Editor.NombreOriginalCarta);
        Assert.Equal(Localizacion.Texto("Mensaje.AdjuntoDemasiadoGrande"), Assert.Single(dialogo.Avisos));
    }

    private static string CrearFicheroDeBytes(int bytes)
    {
        string ruta = Path.Combine(TestDb.NuevaCarpeta(), "documento.pdf");
        using FileStream fichero = File.Create(ruta);
        fichero.SetLength(bytes);
        return ruta;
    }

    [Fact]
    public void Guardar_ConElCvAdjuntado_GuardaElContenidoEnLaBase()
    {
        using var db = TestDb.NuevoContexto();
        string origen = Path.Combine(TestDb.NuevaCarpeta(), "mi-cv.pdf");
        File.WriteAllText(origen, "cv");
        var dialogo = new DialogoFalso { FicheroElegido = origen };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        var solicitud = new SolicitudBuilder().ConEmpresa("ACME").ConPuesto("Dev").Construir();
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        vm.Recargar();
        vm.SolicitudSeleccionada = solicitud;

        vm.AdjuntarCvCommand.Execute(null);
        vm.GuardarCommand.Execute(null);

        DocumentosSolicitud documentos = db.Set<DocumentosSolicitud>().Single();
        Assert.Equal(File.ReadAllBytes(origen), documentos.Cv);
        Assert.Equal("mi-cv.pdf", db.Solicitudes.Single().NombreOriginalCv);
    }

    [Fact]
    public void Guardar_ConElCvAdjuntadoEnUnaCandidaturaNueva_GuardaElContenidoEnLaBase()
    {
        using var db = TestDb.NuevoContexto();
        string origen = Path.Combine(TestDb.NuevaCarpeta(), "mi-cv.pdf");
        File.WriteAllText(origen, "cv nuevo");
        var dialogo = new DialogoFalso { FicheroElegido = origen };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        vm.NuevaCommand.Execute(null);
        vm.RellenarObligatorios("ACME", "Dev");
        vm.AdjuntarCvCommand.Execute(null);

        vm.GuardarCommand.Execute(null);

        Assert.Null(vm.Editor);
        DocumentosSolicitud documentos = db.Set<DocumentosSolicitud>().Single();
        Assert.Equal(File.ReadAllBytes(origen), documentos.Cv);
        Assert.Equal("mi-cv.pdf", db.Solicitudes.Single().NombreOriginalCv);
    }

    [Fact]
    public void Guardar_ConUnaCandidaturaNuevaSiSaveChangesFalla_ConservaElDocumentoYPermiteReintentar()
    {
        string ruta = TestDb.NuevaRuta();
        var interceptor = new FalloSaveChangesUnaVez();
        using var db = new AppDbContextConFallo(ruta, interceptor);
        db.Database.EnsureCreated();
        string origen = Path.Combine(TestDb.NuevaCarpeta(), "mi-cv.pdf");
        File.WriteAllText(origen, "cv pendiente");
        var dialogo = new DialogoFalso { FicheroElegido = origen };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        vm.NuevaCommand.Execute(null);
        vm.RellenarObligatorios("ACME", "Dev");
        vm.AdjuntarCvCommand.Execute(null);
        interceptor.Fallar = true;

        vm.GuardarCommand.Execute(null);

        Assert.NotNull(vm.Editor);
        Assert.Empty(db.Solicitudes.AsNoTracking());
        Assert.Empty(db.Set<DocumentosSolicitud>().AsNoTracking());

        vm.GuardarCommand.Execute(null);

        Assert.Null(vm.Editor);
        DocumentosSolicitud documentos = db.Set<DocumentosSolicitud>().Single();
        Assert.Equal(File.ReadAllBytes(origen), documentos.Cv);
        Assert.Equal("mi-cv.pdf", db.Solicitudes.AsNoTracking().Single().NombreOriginalCv);
    }

    [Fact]
    public void Guardar_ConElCvSustituido_ActualizaElContenidoEnLaBase()
    {
        using var db = TestDb.NuevoContexto();
        string origen = Path.Combine(TestDb.NuevaCarpeta(), "cv-nuevo.pdf");
        File.WriteAllText(origen, "cv nuevo");
        var dialogo = new DialogoFalso { FicheroElegido = origen };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        var solicitud = new SolicitudBuilder()
            .ConEmpresa("ACME")
            .ConPuesto("Dev")
            .ConNombreOriginalCv("cv.pdf")
            .Construir();
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        GuardarDocumentos(db, solicitud.Id, [1], null);
        vm.Recargar();
        vm.SolicitudSeleccionada = solicitud;

        vm.AdjuntarCvCommand.Execute(null);
        vm.GuardarCommand.Execute(null);

        DocumentosSolicitud documentos = db.Set<DocumentosSolicitud>().Single();
        Assert.Equal(File.ReadAllBytes(origen), documentos.Cv);
        Assert.Equal("cv-nuevo.pdf", db.Solicitudes.Single().NombreOriginalCv);
    }

    [Fact]
    public void Guardar_ConElCvQuitado_VaciaElContenidoEnLaBase()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);
        var solicitud = new SolicitudBuilder()
            .ConEmpresa("ACME")
            .ConPuesto("Dev")
            .ConNombreOriginalCv("cv.pdf")
            .ConNombreOriginalCarta("carta.pdf")
            .Construir();
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        GuardarDocumentos(db, solicitud.Id, [1], [2]);
        vm.Recargar();
        vm.SolicitudSeleccionada = solicitud;

        vm.QuitarCvCommand.Execute(null);
        vm.GuardarCommand.Execute(null);

        DocumentosSolicitud documentos = db.Set<DocumentosSolicitud>().Single();
        Assert.Null(documentos.Cv);
        Assert.Equal([2], documentos.Carta);
        Assert.Null(db.Solicitudes.Single().NombreOriginalCv);
    }

    [Fact]
    public void Guardar_SiSaveChangesFalla_ConservaElContenidoPendienteYPermiteReintentar()
    {
        string ruta = TestDb.NuevaRuta();
        var interceptor = new FalloSaveChangesUnaVez();
        using var db = new AppDbContextConFallo(ruta, interceptor);
        db.Database.EnsureCreated();
        string origen = Path.Combine(TestDb.NuevaCarpeta(), "mi-cv.pdf");
        File.WriteAllText(origen, "cv pendiente");
        var dialogo = new DialogoFalso { FicheroElegido = origen };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        var solicitud = new SolicitudBuilder().ConEmpresa("ACME").ConPuesto("Dev").Construir();
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        vm.Recargar();
        vm.SolicitudSeleccionada = solicitud;

        vm.AdjuntarCvCommand.Execute(null);
        interceptor.Fallar = true;

        vm.GuardarCommand.Execute(null);

        Assert.NotNull(vm.Editor);
        Assert.Empty(db.Set<DocumentosSolicitud>().AsNoTracking());

        vm.GuardarCommand.Execute(null);

        Assert.Null(vm.Editor);
        DocumentosSolicitud documentos = db.Set<DocumentosSolicitud>().Single();
        Assert.Equal(File.ReadAllBytes(origen), documentos.Cv);
        Assert.Equal("mi-cv.pdf", db.Solicitudes.Single().NombreOriginalCv);
    }

    [Fact]
    public void AdjuntarCv_DosVecesAntesDeGuardar_ConservaSoloElUltimo()
    {
        using var db = TestDb.NuevoContexto();
        string primero = Path.Combine(TestDb.NuevaCarpeta(), "cv-1.pdf");
        string segundo = Path.Combine(TestDb.NuevaCarpeta(), "cv-2.pdf");
        File.WriteAllText(primero, "uno");
        File.WriteAllText(segundo, "dos");
        var dialogo = new DialogoFalso { FicheroElegido = primero };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        vm.NuevaCommand.Execute(null);
        vm.RellenarObligatorios("ACME", "Dev");

        vm.AdjuntarCvCommand.Execute(null);
        dialogo.FicheroElegido = segundo;
        vm.AdjuntarCvCommand.Execute(null);

        Assert.Equal(File.ReadAllBytes(segundo), vm.Editor!.CvContenido);
        Assert.Equal("cv-2.pdf", vm.Editor.NombreOriginalCv);
    }

    [Fact]
    public void QuitarCv_TrasAdjuntar_LimpiaElContenidoYElNombre()
    {
        using var db = TestDb.NuevoContexto();
        string origen = Path.Combine(TestDb.NuevaCarpeta(), "cv.pdf");
        File.WriteAllText(origen, "cv");
        var dialogo = new DialogoFalso { FicheroElegido = origen };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        vm.NuevaCommand.Execute(null);
        vm.AdjuntarCvCommand.Execute(null);

        vm.QuitarCvCommand.Execute(null);

        Assert.Null(vm.Editor!.CvContenido);
        Assert.Null(vm.Editor.NombreOriginalCv);
    }

    [Fact]
    public void QuitarCv_SinEdicionNoHaceNada()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);

        vm.QuitarCvCommand.Execute(null);

        Assert.Null(vm.Editor);
    }

    [Fact]
    public void QuitarCarta_TrasAdjuntar_LimpiaElContenidoYElNombre()
    {
        using var db = TestDb.NuevoContexto();
        string origen = Path.Combine(TestDb.NuevaCarpeta(), "carta.pdf");
        File.WriteAllText(origen, "carta");
        var dialogo = new DialogoFalso { FicheroElegido = origen };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        vm.NuevaCommand.Execute(null);
        vm.AdjuntarCartaCommand.Execute(null);

        vm.QuitarCartaCommand.Execute(null);

        Assert.Null(vm.Editor!.CartaContenido);
        Assert.Null(vm.Editor.NombreOriginalCarta);
    }

    [Fact]
    public void AbrirAdjunto_ConTipoNulo_NoHaceNada()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso();
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        vm.NuevaCommand.Execute(null);

        vm.AbrirAdjuntoCommand.Execute(null);

        Assert.Empty(dialogo.Informes);
        Assert.Empty(dialogo.AdjuntosAbiertos);
    }

    [Fact]
    public void AbrirAdjunto_ConEditorSinSolicitudAbierta_InformaSinDocumento()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso();
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        vm.Editor = new SolicitudEdicionViewModel(
            new SolicitudBuilder().ConNombreOriginalCv("cv.pdf").Construir());

        vm.AbrirAdjuntoCommand.Execute(TipoAdjunto.Cv);

        Assert.Single(dialogo.Informes);
        Assert.Empty(dialogo.AdjuntosAbiertos);
    }

    [Fact]
    public void Guardar_SinTocarElCv_ConservaElDocumentoGuardado()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);
        var solicitud = new SolicitudBuilder()
            .ConEmpresa("ACME")
            .ConPuesto("Dev")
            .ConNombreOriginalCv("cv.pdf")
            .Construir();
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        GuardarDocumentos(db, solicitud.Id, [1], null);
        vm.Recargar();
        vm.SolicitudSeleccionada = solicitud;

        vm.Editor!.Puesto = "Otro";
        vm.GuardarCommand.Execute(null);

        Assert.Equal([1], db.Set<DocumentosSolicitud>().Single().Cv);
        Assert.Equal("cv.pdf", db.Solicitudes.Single().NombreOriginalCv);
    }

    [Fact]
    public void AdjuntoCv_SinFicheroMuestraElTextoDeSinAdjuntar()
    {
        using var db = TestDb.NuevoContexto();
        using var vm = MainViewModelDePrueba.Crear(db);
        vm.NuevaCommand.Execute(null);

        Adjunto cv = vm.Editor!.AdjuntoCv;

        Assert.Equal(Localizacion.Texto("Adjuntos.CurriculumSinAdjuntar"), cv.Nombre);
    }

    [Fact]
    public void AbrirAdjunto_ConLosDocumentosGuardados_LosEscribeEnUnTemporalYLosPasaAlVisor()
    {
        using var db = TestDb.NuevoContexto();
        string carpeta = TestDb.NuevaCarpeta();
        var dialogo = new DialogoFalso();
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo, carpetaTemporales: carpeta);
        var solicitud = new SolicitudBuilder()
            .ConEmpresa("ACME")
            .ConPuesto("Dev")
            .ConNombreOriginalCv("mi-cv.pdf")
            .ConNombreOriginalCarta("mi-carta.pdf")
            .Construir();
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        GuardarDocumentos(db, solicitud.Id, [1, 2, 3], [4, 5]);

        // Sin la fila en seguimiento se prueba que se lee de la base, no del contexto.
        db.ChangeTracker.Clear();
        vm.Recargar();
        vm.SolicitudSeleccionada = vm.Solicitudes.Single(s => s.Id == solicitud.Id);

        vm.AbrirAdjuntoCommand.Execute(TipoAdjunto.Cv);
        vm.AbrirAdjuntoCommand.Execute(TipoAdjunto.Carta);

        string cv = dialogo.AdjuntosAbiertos[0];
        string carta = dialogo.AdjuntosAbiertos[1];
        Assert.Equal("mi-cv.pdf", Path.GetFileName(cv));
        Assert.Equal([1, 2, 3], File.ReadAllBytes(cv));
        Assert.Equal("mi-carta.pdf", Path.GetFileName(carta));
        Assert.Equal([4, 5], File.ReadAllBytes(carta));
        Assert.StartsWith(carpeta, cv, StringComparison.Ordinal);
        Assert.Empty(db.ChangeTracker.Entries<DocumentosSolicitud>());
    }

    [Fact]
    public void AbrirAdjunto_ConBlobJustoEnElLimite_LoAbre()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso();
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo, carpetaTemporales: TestDb.NuevaCarpeta());
        var solicitud = new SolicitudBuilder()
            .ConEmpresa("ACME")
            .ConPuesto("Dev")
            .ConNombreOriginalCv("mi-cv.pdf")
            .Construir();
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        byte[] justoEnElLimite = new byte[AdjuntosHelper.TamanoMaximoBytes];
        GuardarDocumentos(db, solicitud.Id, justoEnElLimite, null);
        db.ChangeTracker.Clear();
        vm.Recargar();
        vm.SolicitudSeleccionada = vm.Solicitudes.Single(s => s.Id == solicitud.Id);

        vm.AbrirAdjuntoCommand.Execute(TipoAdjunto.Cv);

        string ruta = Assert.Single(dialogo.AdjuntosAbiertos);
        Assert.Equal(AdjuntosHelper.TamanoMaximoBytes, new FileInfo(ruta).Length);
    }

    [Fact]
    public void AbrirAdjunto_ConBlobDemasiadoGrande_AvisaYNoLoAbreNiLoModifica()
    {
        using var db = TestDb.NuevoContexto();
        string carpeta = TestDb.NuevaCarpeta();
        var dialogo = new DialogoFalso();
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo, carpetaTemporales: carpeta);
        var solicitud = new SolicitudBuilder()
            .ConEmpresa("ACME")
            .ConPuesto("Dev")
            .ConNombreOriginalCv("mi-cv.pdf")
            .Construir();
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        byte[] demasiadoGrande = new byte[AdjuntosHelper.TamanoMaximoBytes + 1];
        GuardarDocumentos(db, solicitud.Id, demasiadoGrande, null);
        db.ChangeTracker.Clear();
        vm.Recargar();
        vm.SolicitudSeleccionada = vm.Solicitudes.Single(s => s.Id == solicitud.Id);

        vm.AbrirAdjuntoCommand.Execute(TipoAdjunto.Cv);

        Assert.Equal(
            Localizacion.Texto("Mensaje.AdjuntoGuardadoDemasiadoGrande"),
            Assert.Single(dialogo.Avisos));
        Assert.Empty(dialogo.AdjuntosAbiertos);
        Assert.Empty(Directory.EnumerateFileSystemEntries(carpeta));
        DocumentosSolicitud guardado = db.Set<DocumentosSolicitud>().Single(d => d.SolicitudId == solicitud.Id);
        Assert.Equal(AdjuntosHelper.TamanoMaximoBytes + 1, guardado.Cv!.Length);
    }

    [Fact]
    public void AbrirAdjunto_ConContenidoPendiente_LoAbreSinGuardar()
    {
        using var db = TestDb.NuevoContexto();
        string origen = Path.Combine(TestDb.NuevaCarpeta(), "mi-cv.pdf");
        File.WriteAllText(origen, "cv pendiente");
        var dialogo = new DialogoFalso { FicheroElegido = origen };
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo, carpetaTemporales: TestDb.NuevaCarpeta());
        vm.NuevaCommand.Execute(null);
        vm.RellenarObligatorios("ACME", "Dev");
        vm.AdjuntarCvCommand.Execute(null);

        vm.AbrirAdjuntoCommand.Execute(TipoAdjunto.Cv);

        string ruta = Assert.Single(dialogo.AdjuntosAbiertos);
        Assert.Equal("mi-cv.pdf", Path.GetFileName(ruta));
        Assert.Equal(File.ReadAllBytes(origen), File.ReadAllBytes(ruta));
    }

    [Fact]
    public void AbrirAdjunto_SinDocumentoInformaYNoLlamaAlVisor()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso();
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        vm.NuevaCommand.Execute(null);

        vm.AbrirAdjuntoCommand.Execute(TipoAdjunto.Cv);

        Assert.Single(dialogo.Informes);
        Assert.Empty(dialogo.AdjuntosAbiertos);
    }

    [Fact]
    public void AbrirAdjunto_SinEditor_NoLlamaAlVisor()
    {
        using var db = TestDb.NuevoContexto();
        var dialogo = new DialogoFalso();
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo);
        vm.NuevaCommand.Execute(null);
        vm.Editor = null;

        vm.AbrirAdjuntoCommand.Execute(TipoAdjunto.Cv);

        // Al no haber editor, el comando retorna temprano sin mostrar informe ni adjunto
        Assert.Empty(dialogo.Informes);
        Assert.Empty(dialogo.AdjuntosAbiertos);
    }

    [Fact]
    public void AbrirAdjunto_CuandoElVisorFalla_Avisa()
    {
        using var db = TestDb.NuevoContexto();
        string origen = Path.Combine(TestDb.NuevaCarpeta(), "cv.pdf");
        File.WriteAllText(origen, "cv");
        var dialogo = new DialogoFalso { VerAdjuntoLanza = true, FicheroElegido = origen };
        string carpeta = TestDb.NuevaCarpeta();
        using var vm = MainViewModelDePrueba.Crear(db, dialogo: dialogo, carpetaTemporales: carpeta);
        vm.NuevaCommand.Execute(null);
        vm.AdjuntarCvCommand.Execute(null);

        vm.AbrirAdjuntoCommand.Execute(TipoAdjunto.Cv);

        Assert.Single(dialogo.Avisos);
        Assert.Empty(Directory.EnumerateFileSystemEntries(carpeta));
    }

    [Fact]
    public void AplicarDocumentos_CConCartaContenido_AsignaCarta()
    {
        using var db = TestDb.NuevoContexto(out string ruta);
        using var vm = MainViewModelDePrueba.Crear(db);
        var solicitud = new SolicitudBuilder().ConEmpresa("ACME").ConPuesto("Dev").Construir();
        db.Solicitudes.Add(solicitud);
        db.SaveChanges();
        vm.Recargar();
        vm.SolicitudSeleccionada = solicitud;

        // Simular que el editor tiene contenido de carta
        vm.Editor!.CartaContenido = [1, 2, 3];
        vm.Editor.NombreOriginalCarta = "carta.pdf";

        vm.GuardarCommand.Execute(null);

        using var otro = new AppDbContext(ruta);
        DocumentosSolicitud documentos = db.Set<DocumentosSolicitud>().Single(d => d.SolicitudId == solicitud.Id);
        Assert.Equal([1, 2, 3], documentos.Carta);
    }

    private static void GuardarDocumentos(AppDbContext db, int solicitudId, byte[]? cv, byte[]? carta)
    {
        var documentos = new DocumentosSolicitud(solicitudId);
        if (cv is not null)
        {
            documentos.AsignarCv(cv);
        }

        if (carta is not null)
        {
            documentos.AsignarCarta(carta);
        }

        db.Set<DocumentosSolicitud>().Add(documentos);
        db.SaveChanges();
    }

    private sealed class FalloSaveChangesUnaVez : SaveChangesInterceptor
    {
        public bool Fallar { get; set; }

        public override InterceptionResult<int> SavingChanges(
            DbContextEventData eventData,
            InterceptionResult<int> result)
        {
            if (this.Fallar)
            {
                this.Fallar = false;
                throw new InvalidOperationException("Fallo de prueba en SaveChanges.");
            }

            return result;
        }
    }

    private sealed class AppDbContextConFallo : AppDbContext
    {
        private readonly SaveChangesInterceptor interceptor;

        public AppDbContextConFallo(string ruta, SaveChangesInterceptor interceptor)
            : base(ruta)
        {
            this.interceptor = interceptor;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.AddInterceptors(this.interceptor);
        }
    }
}
