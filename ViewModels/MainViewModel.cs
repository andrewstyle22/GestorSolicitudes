namespace GestorSolicitudes.ViewModels;

using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GestorSolicitudes.Data;
using GestorSolicitudes.Helpers;
using GestorSolicitudes.Infrastructure;
using GestorSolicitudes.Models;
using Microsoft.EntityFrameworkCore;

/// <summary>Lo mínimo que necesita el aviso de la bandeja, sin arrastrar la entidad completa.</summary>
internal sealed record SeguimientoVencido(int Id, string Empresa, string Puesto, DateTime? ProximoSeguimiento);

public sealed partial class MainViewModel : ObservableObject, IDisposable
{
    // La cultura de los números y fechas se toma del idioma activo; los tests que no pasan
    // por el arranque de la app se apoyan en que por defecto el idioma es el castellano.
    private readonly AppDbContext db;
    private readonly IDialogoService dialogo;
    private readonly Action<Idioma> cambiarIdioma;
    private readonly Reloj reloj;
    private readonly EmbudoViewModel embudoVm;
    private readonly GuardadoSolicitud guardado;
    private readonly CambiosPendientes cambiosPendientes;
    private readonly ExportacionCsv exportacionCsv;
    private readonly AdjuntosSolicitud adjuntos;
    private readonly CopiaSeguridad copiaSeguridad;
    private bool actualizandoIdioma;

    // Constructor con base de datos, preferencias y servicios propios: los tests usan una base
    // temporal, no tocan la preferencia real de %APPDATA% y observan los avisos con un falso.
    // Sin cambiarIdioma, cambiar la propiedad no toca la cultura global: en producción se pasa
    // Localizacion.Cambiar.
    internal MainViewModel(
        AppDbContext db,
        IDialogoService dialogo,
        string? rutaColumnas = null,
        Action<Idioma>? cambiarIdioma = null,
        string? rutaPreferenciaCsv = null,
        string? carpetaTemporales = null,
        Reloj? reloj = null)
    {
        this.db = db;
        this.reloj = reloj ?? new Reloj();
        this.embudoVm = new EmbudoViewModel(db, this.reloj);
        this.embudoVm.PropertyChanged += (_, e) => this.OnPropertyChanged(e.PropertyName);
        this.ColumnasVm = new ColumnasViewModel(rutaColumnas);
        this.dialogo = dialogo;
        this.guardado = new GuardadoSolicitud(db, dialogo);
        this.cambiosPendientes = new CambiosPendientes(db, dialogo);
        this.cambiarIdioma = cambiarIdioma ?? (_ => { });
        this.exportacionCsv = new ExportacionCsv(db, dialogo, this.reloj, rutaPreferenciaCsv);
        this.adjuntos = new AdjuntosSolicitud(db, dialogo, carpetaTemporales);
        this.copiaSeguridad = new CopiaSeguridad(db, dialogo, this.reloj);

        // Asignación directa al campo: el valor por defecto de los calendarios, antes de la primera recarga.
        this.fechaDesde = this.reloj.Hoy;
        this.fechaHasta = this.reloj.Hoy;

        this.CargarTextosLocalizados();

        // Asignación directa al campo para no disparar la recarga dos veces.
        this.estadoFiltroItem = this.EstadosFiltro[0];
        this.embudoVm.GranularidadEmbudoItem = this.GranularidadesEmbudo[0];

        Localizacion.IdiomaCambiado += this.CuandoCambiaIdioma;

        this.Recargar();
    }

    /// <summary>
    /// Se desengancha del evento estático de idioma: si no, cada ViewModel construido
    /// (los tests crean decenas) queda retenido para siempre.
    /// </summary>
    public void Dispose()
    {
        Localizacion.IdiomaCambiado -= this.CuandoCambiaIdioma;
        GC.SuppressFinalize(this);
    }

    // ---------------------------------------------------------------- Listas
    [ObservableProperty]
    private IReadOnlyList<EnumItem> estados = Array.Empty<EnumItem>();

    [ObservableProperty]
    private IReadOnlyList<EnumItem> estadosFiltro = Array.Empty<EnumItem>();

    [ObservableProperty]
    private IReadOnlyList<EnumItem> modalidades = Array.Empty<EnumItem>();

    [ObservableProperty]
    private IReadOnlyList<EnumItem> tiposEvento = Array.Empty<EnumItem>();

    /// <summary>Gets mes / semana / día para el desplegable de la gráfica.</summary>
    public IReadOnlyList<EnumItem> GranularidadesEmbudo
    {
        get => this.embudoVm.GranularidadesEmbudo;
        set => this.embudoVm.GranularidadesEmbudo = value;
    }

    /// <summary>Gets vías de contacto (aplicación directa, recruiter, referido...), para el desplegable.</summary>
    [ObservableProperty]
    private IReadOnlyList<EnumItem> origenes = Array.Empty<EnumItem>();

    /// <summary>Gets valores posibles del interés (1 a 5), para el desplegable del panel de detalle.</summary>
    public IReadOnlyList<int> NivelesInteres { get; } = new[] { 1, 2, 3, 4, 5 };

    // ---------------------------------------------------------------- Idioma
    [ObservableProperty]
    private Idioma idiomaActual = Localizacion.IdiomaActual;

    [ObservableProperty]
    private IReadOnlyList<IdiomaItem> idiomasDisponibles = Localizacion.IdiomasDisponibles();

    partial void OnIdiomaActualChanged(Idioma value) => this.cambiarIdioma(value);

    /// <summary>
    /// Reconstruye los desplegables y nombres de idioma con los textos del idioma activo.
    /// Los enums se guardan por valor numérico, así que solo cambia el texto mostrado.
    /// </summary>
    private void CargarTextosLocalizados()
    {
        this.Estados = EnumHelper.Valores<EstadoSolicitud>();
        this.Modalidades = EnumHelper.Valores<Modalidad>();
        this.TiposEvento = EnumHelper.Valores<TipoEvento>();
        this.Origenes = EnumHelper.Valores<Origen>();
        this.GranularidadesEmbudo = EnumHelper.Valores<GranularidadEmbudo>();

        this.EstadosFiltro = new List<EnumItem> { new(null, Localizacion.Texto("Filtro.TodosLosEstados")) }
            .Concat(this.Estados)
            .ToList();

        // IdiomasDisponibles no se toca aquí a propósito: los tres nombres son fijos
        // (cada uno en su propia lengua), y reconstruir la lista forzaría al ComboBox
        // del selector a re-sincronizar su selección.

        // Los nombres de las columnas ocultables salen del diccionario, así que también
        // se releen al cambiar de idioma.
        this.ColumnasVm.RefrescarNombres();

        // El editor arma sus listas de estado al vuelo; hay que avisarle del cambio de idioma.
        this.Editor?.RefrescarListasDelEstado();
    }

    // ---------------------------------------------------------------- Columnas

    /// <summary>Preferencia de columnas visibles y estado del panel del botón "Columnas".</summary>
    public ColumnasViewModel ColumnasVm { get; }

    /// <summary>
    /// Al cambiar de idioma: se refrescan los desplegables, la lista, las estadísticas y la
    /// gráfica para que lo que no se repinta solo (combos, celdas del DataGrid) lo haga.
    /// </summary>
    /// <remarks>
    /// Se puede invocar directamente con el idioma activo para probar el refresco sin mutar
    /// el idioma global ni escribir la preferencia en %APPDATA%.
    /// </remarks>
    internal void CuandoCambiaIdioma(object? sender, Idioma idioma)
    {
        // El ComboBox se sincroniza aunque el cambio venga de fuera del ViewModel.
        this.IdiomaActual = idioma;

        EstadoSolicitud? filtro = this.EstadoFiltroItem?.Valor as EstadoSolicitud?;

        // Mientras se reasignan los desplegables, el filtro no debe recargar por su cuenta:
        // la recarga se hace una sola vez al final.
        this.actualizandoIdioma = true;
        try
        {
            this.CargarTextosLocalizados();

            // El item seleccionado del filtro pertenecía a la lista anterior: se reencuentra
            // por valor en la nueva (los objetos son distintos aunque representen lo mismo).
            this.EstadoFiltroItem = this.EstadosFiltro.FirstOrDefault(i => Equals(i.Valor, filtro))
                ?? this.EstadosFiltro[0];

            this.RefrescarItemGranularidad();

            // Los botones de la gráfica usan un convertidor: se notifica para que se re-evalúen.
            this.OnPropertyChanged(nameof(this.VerGrafica));

            // El título de la gráfica se arma en el ViewModel con el texto de la granularidad.
            this.OnPropertyChanged(nameof(this.TituloGrafica));
            this.embudoVm.RecargarSiVisible();
        }
        finally
        {
            this.actualizandoIdioma = false;
        }

        this.Recargar();
    }

    [ObservableProperty]
    private ObservableCollection<Solicitud> solicitudes = [];

    // ---------------------------------------------------------------- Paginación

    /// <summary>Filas por página que ofrece el desplegable; cero muestra todas.</summary>
    public IReadOnlyList<int> TamanosPagina { get; } = new[] { 5, 10, 20, 30, 0 };

    [ObservableProperty]
    private int tamanoPagina = 10;

    // Al cambiar el tamaño se repagina la lista, quedándose en la página actual si sigue existiendo.
    partial void OnTamanoPaginaChanged(int value) => this.Recargar();

    /// <summary>Página actual, el rango y si se puede mover cada flecha: un solo estado.</summary>
    [ObservableProperty]
    private ResultadoPagina<Solicitud> pagina =
        new(Array.Empty<Solicitud>(), 1, 0, 0, 0, 0);

    /// <summary>Texto "1-10 de 47" que se ve junto a las flechas.</summary>
    public string RangoPagina => this.Pagina.Total == 0
        ? $"0 {Localizacion.Texto("Paginacion.De")} 0"
        : $"{this.Pagina.Desde + 1}-{this.Pagina.Hasta} {Localizacion.Texto("Paginacion.De")} {this.Pagina.Total}";

    [RelayCommand]
    private void IrAInicio() => this.IrAPagina(1);

    [RelayCommand]
    private void IrAtras() => this.IrAPagina(this.Pagina.PaginaActual - 1);

    [RelayCommand]
    private void IrAdelante() => this.IrAPagina(this.Pagina.PaginaActual + 1);

    [RelayCommand]
    private void IrAlFinal() => this.IrAPagina(this.Pagina.TotalPaginas);

    private void IrAPagina(int pagina)
    {
        int destino = Math.Clamp(pagina, 1, Math.Max(this.Pagina.TotalPaginas, 1));

        if (destino == this.Pagina.PaginaActual)
        {
            return;
        }

        // Recargar vuelve a filtrar la base y vuelve a recortar: un solo camino para los filtros
        // y para las flechas, sin listas intermedias que se queden desfasadas.
        this.Recargar(destino);
    }

    /// <summary>
    /// Vuelca en <see cref="Solicitudes"/> la página actual de <paramref name="filtradas"/> y
    /// recalcula el rango y los botones. El recorte lo hace <see cref="Paginador"/>; aquí solo
    /// se formatea el rango con el idioma activo. WPF no pagina las vistas de colección, así que
    /// la exportación a CSV no pasa por esta lista y sigue saliendo entera.
    /// </summary>
    private void Paginar(List<Solicitud> filtradas, int? pagina = null)
    {
        this.Pagina = Paginador.Paginar(
            filtradas,
            this.TamanoPagina,
            pagina ?? this.Pagina.PaginaActual);

        this.Solicitudes = new ObservableCollection<Solicitud>(this.Pagina.Elementos);

        // La colección nueva hace que el DataGrid pierda la fila: se repone si sigue en la página,
        // para que el panel abierto y la selección no se contradigan.
        if (this.solicitudAbierta is Solicitud abierta && this.Pagina.Elementos.Contains(abierta))
        {
            this.SeleccionarSinAviso(abierta);
        }

        // El rango es texto traducido: se recalcula aunque la página sea la misma (cambio de idioma).
        this.OnPropertyChanged(nameof(this.RangoPagina));
    }

    // Orden elegido en la cabecera de la tabla; null es el orden por defecto (envío reciente).
    private string? campoOrden;
    private bool ordenDescendente;

    /// <summary>
    /// Ordena la lista filtrada entera y vuelve a paginar. El campo es el nombre de la propiedad
    /// que muestra la columna; lo llama la ventana desde el evento de ordenación del DataGrid.
    /// </summary>
    internal void Ordenar(string campo, bool descendente)
    {
        this.campoOrden = campo;
        this.ordenDescendente = descendente;
        this.Recargar();
    }

    /// <summary>
    /// Aplica el orden de la cabecera sobre las filas filtradas, antes de recortar la página: así
    /// ordenar no se limita a las filas que se ven.
    /// </summary>
    private List<Solicitud> OrdenarLista(List<Solicitud> lista) => this.campoOrden switch
    {
        nameof(Solicitud.Empresa) => this.Dirigir(lista, s => s.Empresa),
        nameof(Solicitud.Puesto) => this.Dirigir(lista, s => s.Puesto),
        nameof(Solicitud.FechaSolicitud) => this.Dirigir(lista, s => s.FechaSolicitud),
        nameof(Solicitud.FechaPrimeraRespuesta) => this.Dirigir(lista, s => s.FechaPrimeraRespuesta),
        nameof(Solicitud.FechaEntrevista) => this.Dirigir(lista, s => s.FechaEntrevista),
        nameof(Solicitud.ProximoSeguimiento) => this.Dirigir(lista, s => s.ProximoSeguimiento),
        nameof(Solicitud.Interes) => this.Dirigir(lista, s => s.Interes),
        nameof(Solicitud.Portal) => this.Dirigir(lista, s => s.Portal),
        _ => lista,
    };

    private List<Solicitud> Dirigir<T>(List<Solicitud> lista, Func<Solicitud, T> clave) =>
        (this.ordenDescendente ? lista.OrderByDescending(clave) : lista.OrderBy(clave)).ToList();

    // ---------------------------------------------------------------- Filtros
    [ObservableProperty]
    private string textoBusqueda = string.Empty;

    partial void OnTextoBusquedaChanged(string value) => Recargar();

    [ObservableProperty]
    private EnumItem? estadoFiltroItem;

    partial void OnEstadoFiltroItemChanged(EnumItem? value)
    {
        if (!this.actualizandoIdioma)
        {
            this.Recargar();
        }
    }

    [ObservableProperty]
    private bool soloAbiertas;

    partial void OnSoloAbiertasChanged(bool value) => Recargar();

    [ObservableProperty]
    private bool soloConSeguimientoPendiente;

    partial void OnSoloConSeguimientoPendienteChanged(bool value) => Recargar();

    [ObservableProperty]
    private bool soloReabiertas;

    partial void OnSoloReabiertasChanged(bool value) => Recargar();

    [ObservableProperty]
    private bool soloCerradas;

    partial void OnSoloCerradasChanged(bool value) => Recargar();

    /// <summary>
    /// Abre y cierra el Popup de filtros de estado. Es solo estado de UI: no recarga nada.
    /// </summary>
    [ObservableProperty]
    private bool panelEstadosAbierto;

    // Rango de fechas de la solicitud. Se aplica al pulsar Buscar, no al elegir cada fecha:
    // los calendarios muestran hoy, pero el filtro arranca en «sin rango».
    [ObservableProperty]
    private DateTime? fechaDesde;

    [ObservableProperty]
    private DateTime? fechaHasta;

    private DateTime? desdeAplicada;
    private DateTime? hastaAplicada;

    /// <summary>Popups de los dos calendarios del filtro. Solo estado de UI.</summary>
    [ObservableProperty]
    private bool panelDesdeAbierto;

    [ObservableProperty]
    private bool panelHastaAbierto;

    [RelayCommand]
    private void BuscarFechas()
    {
        this.desdeAplicada = this.FechaDesde;
        this.hastaAplicada = this.FechaHasta;
        this.Recargar();
    }

    /// <summary>Quita el rango de fechas y recarga; los demás filtros siguen como estén.</summary>
    [RelayCommand]
    private void LimpiarFechas()
    {
        this.FechaDesde = this.reloj.Hoy;
        this.FechaHasta = this.reloj.Hoy;
        this.desdeAplicada = null;
        this.hastaAplicada = null;
        this.Recargar();
    }

    [RelayCommand]
    private void DesdeHoy()
    {
        this.FechaDesde = this.reloj.Hoy;
        this.PanelDesdeAbierto = false;
    }

    [RelayCommand]
    private void HastaHoy()
    {
        this.FechaHasta = this.reloj.Hoy;
        this.PanelHastaAbierto = false;
    }

    // ---------------------------------------------------------------- Selección
    [ObservableProperty]
    private Solicitud? solicitudSeleccionada;

    partial void OnSolicitudSeleccionadaChanged(Solicitud? value) => this.Seleccionar(value);

    /// <summary>
    /// Abre una fila en el panel de detalle. Hace E/S a propósito (carga el historial, que
    /// solo usa el detalle) y por eso es un método explícito: el setter existe solo porque
    /// el DataGrid enlaza <c>SelectedItem</c> en dos direcciones.
    /// </summary>
    private void Seleccionar(Solicitud? value)
    {
        // Ignoramos el null que manda el DataGrid al recargar la lista o al pulsar "Nueva", y la
        // selección que reponemos abajo: si no, el setter volvería a entrar aquí.
        if (value is null || this.reponiendoSeleccion)
        {
            return;
        }

        // El DataGrid ya ha cambiado la fila cuando llega el aviso: si se cancela, se repone.
        if (!ReferenceEquals(value, this.solicitudAbierta) && !this.ResolverCambiosPendientes())
        {
            this.SeleccionarSinAviso(this.solicitudAbierta);
            return;
        }

        // Descartar vacía el ChangeTracker: la fila elegida llega desenganchada.
        if (this.db.Entry(value).State == EntityState.Detached)
        {
            this.db.Attach(value);
        }

        this.db.Entry(value).Collection(s => s.Eventos).Load();
        this.Abrir(value);

        // Guardar cerró el panel y dejó la selección en null; la fila pedida sigue siendo esta.
        this.SeleccionarSinAviso(value);
    }

    /// <summary>Cambia la fila seleccionada sin pasar otra vez por el aviso de cambios.</summary>
    private void SeleccionarSinAviso(Solicitud? value)
    {
        this.reponiendoSeleccion = true;
        try
        {
            this.SolicitudSeleccionada = value;
        }
        finally
        {
            this.reponiendoSeleccion = false;
        }
    }

    /// <summary>Hay una solicitud abierta en el panel de detalle.</summary>
    public bool TieneEdicion => this.solicitudAbierta is not null;

    /// <summary>Búfer de edición del panel de detalle; se recrea al abrir cada solicitud.</summary>
    [ObservableProperty]
    private SolicitudEdicionViewModel? editor;

    /// <summary>
    /// La entidad solo se toca al guardar: mientras tanto, la edición vive en <see cref="Editor"/>.
    /// </summary>
    private Solicitud? solicitudAbierta;

    // Mientras se repone la selección desde el propio manejador, el setter no debe repetir el aviso.
    private bool reponiendoSeleccion;

    // El editor se recrea con cada solicitud abierta.
    private void Abrir(Solicitud? value)
    {
        this.solicitudAbierta = value;
        this.Editor = value is null ? null : new SolicitudEdicionViewModel(value, this.reloj);
        this.OnPropertyChanged(nameof(this.TieneEdicion));
    }

    // ---------------------------------------------------------------- Estadísticas
    [ObservableProperty]
    private int totalSolicitudes;
    [ObservableProperty]
    private int procesosAbiertos;
    [ObservableProperty]
    private int enEntrevista;
    [ObservableProperty]
    private int ofertasRecibidas;
    [ObservableProperty]
    private int seguimientosPendientes;
    [ObservableProperty]
    private string tasaRespuesta = "—";
    [ObservableProperty]
    private string mediaDiasRespuesta = "—";

    // ---------------------------------------------------------------- Gráfica de embudo
    public bool VerGrafica
    {
        get => this.embudoVm.VerGrafica;
        set => this.embudoVm.VerGrafica = value;
    }

    public IReadOnlyList<EmbudoPeriodo> PeriodosEmbudo => this.embudoVm.PeriodosEmbudo;

    public GranularidadEmbudo GranularidadGrafica
    {
        get => this.embudoVm.GranularidadGrafica;
        set => this.embudoVm.GranularidadGrafica = value;
    }

    public EnumItem? GranularidadEmbudoItem
    {
        get => this.embudoVm.GranularidadEmbudoItem;
        set => this.embudoVm.GranularidadEmbudoItem = value;
    }

    public int DesplazamientoPeriodo
    {
        get => this.embudoVm.DesplazamientoPeriodo;
        set => this.embudoVm.DesplazamientoPeriodo = value;
    }

    public bool PuedeAvanzarPeriodo => this.embudoVm.PuedeAvanzarPeriodo;

    public bool PuedeRetrocederPeriodo => this.embudoVm.PuedeRetrocederPeriodo;

    public string TituloGrafica => this.embudoVm.TituloGrafica;

    internal void RefrescarItemGranularidad() => this.embudoVm.RefrescarItemGranularidad();

    [RelayCommand]
    private void PeriodoAnterior() => this.embudoVm.PeriodoAnterior();

    [RelayCommand]
    private void PeriodoSiguiente() => this.embudoVm.PeriodoSiguiente();

    [RelayCommand]
    private void IrAHoy() => this.embudoVm.IrAHoy();

    // ---------------------------------------------------------------- Carga

    /// <summary>
    /// Recarga la lista, los filtros y las estadísticas. Público: la ventana lo
    /// usa para refrescar los contadores tras avisar de seguimientos vencidos.
    /// Con <paramref name="pagina"/>, repagina sobre esa página en vez de la actual.
    /// </summary>
    public void Recargar(int? pagina = null)
    {
        // Una sola lectura de la tabla por recarga: la cabecera cuenta sobre la base entera y
        // los filtros son en memoria, así que no hace falta repetir la consulta para las
        // estadísticas.
        List<Solicitud> lista = this.db.Solicitudes
            .OrderByDescending(s => s.FechaSolicitud)
            .ThenByDescending(s => s.Id)
            .ToList();

        this.ActualizarEstadisticas(lista);

        if (this.EstadoFiltroItem?.Valor is EstadoSolicitud estado)
        {
            lista = lista.Where(s => s.Estado == estado).ToList();
        }

        // La búsqueda de texto se hace en memoria porque SQLite no sabe ignorar
        // acentos: normalizamos (minúsculas y sin tildes) el texto y los campos.
        if (!string.IsNullOrWhiteSpace(this.TextoBusqueda))
        {
            string texto = TextoHelper.NormalizarBusqueda(this.TextoBusqueda);
            lista = lista.Where(s => CamposBuscables(s).Contains(texto)).ToList();
        }

        // EstaAbierta y SeguimientoPendiente son [NotMapped]: se filtran en memoria.
        if (this.SoloAbiertas)
        {
            lista = lista.Where(s => s.EstaAbierta).ToList();
        }

        if (this.SoloConSeguimientoPendiente)
        {
            lista = lista.Where(s => s.SeguimientoPendienteEn(this.reloj.Hoy)).ToList();
        }

        if (this.SoloReabiertas)
        {
            lista = lista.Where(s => s.FueReabierta).ToList();
        }

        if (this.SoloCerradas)
        {
            lista = lista.Where(s => !s.EstaAbierta).ToList();
        }

        // Rango inclusivo sobre la fecha de envío; cada extremo es opcional y solo cuenta
        // cuando se ha pulsado Buscar.
        if (this.desdeAplicada is DateTime desde)
        {
            lista = lista.Where(s => s.FechaSolicitud >= desde).ToList();
        }

        if (this.hastaAplicada is DateTime hasta)
        {
            lista = lista.Where(s => s.FechaSolicitud <= hasta).ToList();
        }

        this.Paginar(this.OrdenarLista(lista), pagina);
        this.embudoVm.ActualizarLimites();
    }

    /// <summary>
    /// Los campos del buscador en una sola cadena ya normalizada. Se separan con salto de
    /// línea para que una búsqueda no case a caballo entre dos campos.
    /// </summary>
    private static string CamposBuscables(Solicitud solicitud) =>
        TextoHelper.NormalizarBusqueda(string.Join(
            '\n',
            solicitud.Empresa,
            solicitud.Puesto,
            solicitud.Tecnologias,
            solicitud.Ubicacion,
            solicitud.Portal));

    /// <summary>
    /// La cabecera mide la base entera, no la lista filtrada: los filtros solo recortan la tabla.
    /// Así los totales no bailan al buscar o al marcar «Solo abiertas».
    /// </summary>
    /// <remarks>
    /// Se calcula sobre la lista completa que <see cref="Recargar"/> ya ha leído: la consulta
    /// trae todas las entidades, así que repetirla solo para contar era una lectura de más.
    /// </remarks>
    private void ActualizarEstadisticas(IReadOnlyList<Solicitud> solicitudes)
    {
        ResumenEstadisticas resumen = EstadisticasSolicitud.Calcular(solicitudes, this.reloj.Hoy);

        this.TotalSolicitudes = resumen.Total;
        this.ProcesosAbiertos = resumen.Abiertas;
        this.OfertasRecibidas = resumen.Ofertas;
        this.EnEntrevista = resumen.EnEntrevista;
        this.SeguimientosPendientes = resumen.SeguimientosPendientes;
        this.TasaRespuesta = FormatearTasaRespuesta(resumen.TasaRespuesta);
        this.MediaDiasRespuesta = FormatearMediaDiasRespuesta(resumen.MediaDiasRespuesta);
    }

    private static string FormatearTasaRespuesta(double? tasa) =>
        tasa is double valor
            ? valor.ToString("P0", Localizacion.CulturaActual)
            : "—";

    private static string FormatearMediaDiasRespuesta(double? media) =>
        media is double valor
            ? $"{valor.ToString("0.#", Localizacion.CulturaActual)} {Localizacion.Texto("Metrica.Dias")}"
            : "—";

    // ---------------------------------------------------------------- Comandos
    [RelayCommand]
    private void ConfigurarGrafica() => this.embudoVm.ConfigurarGrafica();

    private void RecargarEmbudoSiVisible() => this.embudoVm.RecargarSiVisible();

    /// <summary>Seguimientos vencidos de candidaturas abiertas. Lo usa el icono de la bandeja.</summary>
    internal List<SeguimientoVencido> SeguimientosVencidosAhora()
    {
        DateTime hoy = this.reloj.Hoy;
        return this.db.Solicitudes
            .AsNoTracking()
            .Where(s => s.ProximoSeguimiento != null && s.ProximoSeguimiento.Value.Date <= hoy)
            .Where(s => !EstadoSolicitudExtensiones.Cerrados.Contains(s.Estado))
            .Select(s => new SeguimientoVencido(s.Id, s.Empresa, s.Puesto, s.ProximoSeguimiento))
            .ToList();
    }

    // ---------------------------------------------------------------- Adjuntos
    [RelayCommand]
    private void AdjuntarCv() => this.adjuntos.Adjuntar(TipoAdjunto.Cv, this.Editor);

    [RelayCommand]
    private void AdjuntarCarta() => this.adjuntos.Adjuntar(TipoAdjunto.Carta, this.Editor);

    [RelayCommand]
    private void QuitarCv() => AdjuntosSolicitud.Quitar(TipoAdjunto.Cv, this.Editor);

    [RelayCommand]
    private void QuitarCarta() => AdjuntosSolicitud.Quitar(TipoAdjunto.Carta, this.Editor);

    [RelayCommand]
    private void AbrirAdjunto(TipoAdjunto? tipo) =>
        this.adjuntos.Abrir(tipo, this.Editor, this.solicitudAbierta?.Id);

    [RelayCommand]
    private void Nueva()
    {
        if (!this.ResolverCambiosPendientes())
        {
            return;
        }

        this.SolicitudSeleccionada = null;
        this.Abrir(new Solicitud(string.Empty, string.Empty, this.reloj.Proveedor));
    }

    /// <summary>
    /// Crea una candidatura nueva a partir de la seleccionada: util para volver a
    /// aplicar a la misma empresa (otro puesto) o a una oferta muy parecida.
    /// No copia fechas de proceso, contacto, adjuntos ni el enlace, porque casi
    /// seguro cambian; si copia lo que describe la oferta en si.
    /// </summary>
    [RelayCommand]
    private void Duplicar()
    {
        if (this.solicitudAbierta is not Solicitud origen || origen.Id == 0)
        {
            return;
        }

        // Guardar cierra el panel; la copia sale de la entidad, que ya es la guardada.
        if (!this.ResolverCambiosPendientes())
        {
            return;
        }

        Solicitud copia = origen.CrearCopia();
        copia.ActualizarNotas(string.Format(
            Localizacion.Texto("Duplicar.Nota"),
            origen.Id, origen.Empresa, origen.FechaSolicitud.ToString("d", Localizacion.CulturaActual)));

        // La copia se guarda al momento: ya lleva el sufijo y el aviso, y el panel se
        // queda abierto en ella.
        this.SolicitudSeleccionada = null;
        this.Abrir(copia);
        this.TryGuardar();
    }

    /// <summary>
    /// Filtra la lista a todas las candidaturas de la misma empresa (usando la
    /// búsqueda de texto ya existente): la forma más barata de "agrupar por
    /// empresa" sin construir una vista nueva.
    /// </summary>
    [RelayCommand]
    private void VerCandidaturasDeEstaEmpresa()
    {
        if (this.Editor is null || string.IsNullOrWhiteSpace(this.Editor.Empresa))
        {
            return;
        }

        this.TextoBusqueda = this.Editor.Empresa;
    }

    /// <summary>Borra el texto de búsqueda para volver a mostrar la lista completa.</summary>
    [RelayCommand]
    private void LimpiarBusqueda() => this.TextoBusqueda = string.Empty;

    [RelayCommand]
    private void Guardar() => this.TryGuardar();

    /// <summary>
    /// Guarda el panel abierto. Devuelve si se guardó y se cerró el panel; si falta un dato,
    /// se cancela la confirmación de reapertura o falla el guardado, sigue abierto y devuelve false.
    /// </summary>
    internal bool TryGuardar()
    {
        if (this.solicitudAbierta is not Solicitud solicitud)
        {
            return false;
        }

        bool esDuplicado = solicitud.Id == 0 && solicitud.SolicitudAnteriorId is not null;
        if (!this.guardado.TryGuardar(solicitud, this.Editor))
        {
            return false;
        }

        if (esDuplicado)
        {
            // La copia se queda abierta con el nombre ya cambiado antes del aviso.
            this.Recargar();
            this.RecargarEmbudoSiVisible();
            this.Abrir(solicitud);
            this.dialogo.Informar(
                Localizacion.Texto("Mensaje.DuplicadoHecho"),
                Localizacion.Texto("Titulo.DuplicadoHecho"));
            return true;
        }

        this.CerrarEdicion();
        return true;
    }

    /// <summary>
    /// Antes de salir de la candidatura abierta, resuelve los cambios sin guardar. Devuelve si se
    /// puede continuar con la acción pedida: sin cambios o guardados, sí; descartados, sí tras la
    /// misma limpieza que Cancelar; Cancelar, no.
    /// </summary>
    internal bool ResolverCambiosPendientes() =>
        this.cambiosPendientes.Resolver(this.Editor, this.solicitudAbierta, this.TryGuardar);

    /// <summary>Cierra el panel y refresca lista, cabecera y embudo.</summary>
    private void CerrarEdicion()
    {
        this.Recargar();
        this.RecargarEmbudoSiVisible();
        this.SolicitudSeleccionada = null;
        this.Abrir(null);
    }

    [RelayCommand]
    private void Cancelar()
    {
        if (this.solicitudAbierta is not Solicitud)
        {
            return;
        }

        this.cambiosPendientes.Descartar();

        this.Abrir(null);
        this.SolicitudSeleccionada = null;
        this.Recargar();
    }

    [RelayCommand]
    private void Eliminar()
    {
        if (this.solicitudAbierta is null || this.solicitudAbierta.Id == 0)
        {
            return;
        }

        bool confirmado = this.dialogo.Confirmar(
            string.Format(Localizacion.Texto("Mensaje.ConfirmarEliminar"), this.solicitudAbierta.Empresa, this.solicitudAbierta.Puesto),
            Localizacion.Texto("Titulo.Confirmar"));

        if (!confirmado)
        {
            return;
        }

        if (!this.TryEliminarSolicitud(this.solicitudAbierta, out Exception? error))
        {
            this.dialogo.Error(
                string.Format(Localizacion.Texto("Mensaje.NoSePudoEliminar"), error!.Message),
                Localizacion.Texto(Traducciones.ClaveError));
            return;
        }

        this.Abrir(null);
        this.SolicitudSeleccionada = null;
        this.Recargar();
        this.RecargarEmbudoSiVisible();
    }

    /// <summary>
    /// Borra la candidatura de la base. Devuelve <c>false</c> y el fallo en <paramref name="error"/>
    /// si no se pudo borrar, para que el comando avise sin lanzar.
    /// </summary>
    internal bool TryEliminarSolicitud(Solicitud solicitud, out Exception? error)
    {
        try
        {
            this.db.Solicitudes.Remove(solicitud);
            this.db.SaveChanges();
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex;
            return false;
        }
    }

    [RelayCommand]
    private void AbrirEnlace()
    {
        string? url = this.Editor?.EnlaceOferta;
        if (string.IsNullOrWhiteSpace(url))
        {
            return;
        }

        string limpia = url.Trim();
        if (!Enlaces.EsWeb(limpia))
        {
            // El servicio se calla con lo que no es http/https; aquí el usuario se entera.
            this.dialogo.Avisar(Localizacion.Texto("Mensaje.EnlaceNoValido"), Localizacion.Texto(Traducciones.ClaveError));
            return;
        }

        try
        {
            this.dialogo.AbrirEnlace(limpia);
        }
        catch (Exception ex)
        {
            this.dialogo.Avisar(
                string.Format(Localizacion.Texto("Mensaje.NoSePudoAbrirEnlace"), ex.Message),
                Localizacion.Texto(Traducciones.ClaveError));
        }
    }

    [RelayCommand]
    private void AnadirEvento()
    {
        if (this.Editor is not SolicitudEdicionViewModel edicion)
        {
            return;
        }

        edicion.EventosEdicion.Add(new EventoViewModel(this.reloj)
        {
            Tipo = TipoEvento.Nota,
        });
    }

    [RelayCommand]
    private void EliminarEvento(EventoViewModel? evento)
    {
        if (this.Editor is not SolicitudEdicionViewModel edicion || evento is null)
        {
            return;
        }

        if (evento.Original is Evento original
            && original.Id != 0
            && !this.dialogo.Confirmar(
                Localizacion.Texto("Mensaje.ConfirmarEliminarEvento"),
                Localizacion.Texto("Titulo.Confirmar")))
        {
            return;
        }

        edicion.EliminarEvento(evento);
    }

    /// <summary>Popup del menú Guardar (copia de seguridad y exportación CSV). Solo estado de UI.</summary>
    [ObservableProperty]
    private bool panelGuardarAbierto;

    [RelayCommand]
    private void ExportarCsv()
    {
        this.PanelGuardarAbierto = false;
        this.exportacionCsv.Exportar();
    }

    /// <summary>
    /// Copia la base entera (candidaturas y documentos) al fichero que elija el usuario. Primero
    /// resuelve lo editado: una copia hecha antes de guardar no llevaría los últimos cambios.
    /// </summary>
    [RelayCommand]
    private void CopiaSeguridad()
    {
        this.PanelGuardarAbierto = false;

        if (this.ResolverCambiosPendientes())
        {
            this.copiaSeguridad.Copiar();
        }
    }
}
