namespace GestorSolicitudes.ViewModels;

using System.Collections.ObjectModel;
using System.IO;
using System.Text;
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
    private readonly string rutaPreferenciaCsv;
    private readonly string carpetaTemporales;
    private readonly Reloj reloj;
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
        this.ColumnasVm = new ColumnasViewModel(rutaColumnas);
        this.dialogo = dialogo;
        this.cambiarIdioma = cambiarIdioma ?? (_ => { });
        this.rutaPreferenciaCsv = rutaPreferenciaCsv ?? PreferenciaCsv.Ruta;
        this.carpetaTemporales = carpetaTemporales ?? TemporalesAdjuntos.Carpeta;

        // Asignación directa al campo: el valor por defecto de los calendarios, antes de la primera recarga.
        this.fechaDesde = this.reloj.Hoy;
        this.fechaHasta = this.reloj.Hoy;

        this.CargarTextosLocalizados();

        // Asignación directa al campo para no disparar la recarga dos veces.
        this.estadoFiltroItem = this.EstadosFiltro[0];
        this.granularidadEmbudoItem = this.GranularidadesEmbudo[0];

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
    [ObservableProperty]
    private IReadOnlyList<EnumItem> granularidadesEmbudo = Array.Empty<EnumItem>();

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

            if (this.VerGrafica)
            {
                this.ActualizarEmbudo();
            }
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
    [ObservableProperty]
    private bool verGrafica;

    /// <summary>Filas del embudo (una por mes, semana o día) con las cuatro series ya escaladas a porcentaje.</summary>
    [ObservableProperty]
    private IReadOnlyList<EmbudoPeriodo> periodosEmbudo = [];

    /// <summary>Cada cuánto agrupa las barras: mes, semana o día.</summary>
    [ObservableProperty]
    private GranularidadEmbudo granularidadGrafica = GranularidadEmbudo.Mes;

    private EnumItem? granularidadEmbudoItem;

    /// <summary>
    /// Item del desplegable de granularidad. El ComboBox va por SelectedItem y no por
    /// SelectedValue porque, al cambiar de idioma, la lista se reconstruye con objetos nuevos
    /// y SelectedValue se quedaría sin nada seleccionado. Por eso la propiedad está escrita a
    /// mano y no con [ObservableProperty]: EnumItem es un record, así que el item nuevo es igual
    /// al viejo y el setter generado se saltaría la asignación.
    /// </summary>
    public EnumItem? GranularidadEmbudoItem
    {
        get => this.granularidadEmbudoItem;
        set
        {
            this.granularidadEmbudoItem = value;
            this.OnPropertyChanged();

            // El null que el ComboBox puede mandar a mitad de la actualización no cambia nada.
            if (value?.Valor is GranularidadEmbudo granularidad)
            {
                this.GranularidadGrafica = granularidad;
            }
        }
    }

    /// <summary>
    /// Reencuentra en la lista actual el item de la granularidad elegida. Sin esto, tras
    /// cambiar de idioma el desplegable se queda vacío, como se quedaba el filtro de estados.
    /// </summary>
    internal void RefrescarItemGranularidad()
    {
        GranularidadEmbudo granularidad = this.GranularidadGrafica;
        this.GranularidadEmbudoItem = this.GranularidadesEmbudo.FirstOrDefault(i => Equals(i.Valor, granularidad))
            ?? this.GranularidadesEmbudo[0];
    }

    /// <summary>
    /// Cuántos periodos se retrocede desde el actual (0 = el que contiene hoy). Hacia atrás
    /// el tope es la primera solicitud; hacia delante no hay ninguno, porque el futuro no
    /// tiene datos.
    /// </summary>
    [ObservableProperty]
    private int desplazamientoPeriodo;

    /// <summary>Deshabilita la flecha de avanzar cuando ya se está en el periodo actual.</summary>
    [ObservableProperty]
    private bool puedeAvanzarPeriodo;

    /// <summary>Deshabilita la flecha de retroceder cuando la ventana ya llega a la primera solicitud.</summary>
    [ObservableProperty]
    private bool puedeRetrocederPeriodo = true;

    partial void OnGranularidadGraficaChanged(GranularidadEmbudo value)
    {
        this.OnPropertyChanged(nameof(this.TituloGrafica));

        // El suelo se mide en periodos, así que también cambia al cambiar de granularidad.
        this.ActualizarLimitesEmbudo();

        // El desplazamiento se conserva: si estabas tres meses atrás, al pasar a semanas
        // sigues tres semanas atrás, que es el mismo instante de la historia.
        this.RecargarEmbudoSiVisible();
    }

    partial void OnDesplazamientoPeriodoChanged(int value)
    {
        this.PuedeAvanzarPeriodo = value > 0;
        this.ActualizarLimitesEmbudo();
        this.RecargarEmbudoSiVisible();
    }

    /// <summary>
    /// Recalcula si la ventana puede retroceder otro periodo. El suelo es la primera
    /// solicitud; con la base vacía no hay suelo conocido y se deja ir hacia atrás.
    /// </summary>
    private void ActualizarLimitesEmbudo()
    {
        DateTime? primera = this.db.Solicitudes.Min(s => (DateTime?)s.FechaSolicitud);

        this.PuedeRetrocederPeriodo = primera is not DateTime suelo
            || EmbudoHelper.CalcularPeriodos(this.GranularidadGrafica, this.DesplazamientoPeriodo + 1, this.reloj.Hoy)[^1]
                >= EmbudoHelper.InicioDePeriodo(suelo, this.GranularidadGrafica);
    }

    /// <summary>Título de la gráfica, que nombra la granularidad activa (se repinta al cambiar de idioma).</summary>
    public string TituloGrafica => string.Format(
        Localizacion.CulturaActual,
        Localizacion.Texto("Grafica.Titulo"),
        TextoTitulo(this.GranularidadGrafica));

    /// <summary>
    /// Texto de la granularidad que completa el título. Se elige por valor del enum, no por
    /// su número: las claves son TituloMes, TituloSemana y TituloDia.
    /// </summary>
    private static string TextoTitulo(GranularidadEmbudo granularidad) => granularidad switch
    {
        GranularidadEmbudo.Semana => Localizacion.Texto("Grafica.TituloSemana"),
        GranularidadEmbudo.Dia => Localizacion.Texto("Grafica.TituloDia"),
        _ => Localizacion.Texto("Grafica.TituloMes"),
    };

    [RelayCommand]
    private void PeriodoAnterior()
    {
        if (this.PuedeRetrocederPeriodo)
        {
            this.DesplazamientoPeriodo++;
        }
    }

    [RelayCommand]
    private void PeriodoSiguiente() => this.DesplazamientoPeriodo = Math.Max(0, this.DesplazamientoPeriodo - 1);

    /// <summary>Vuelve al periodo actual (el único que se puede alcanzar hacia delante).</summary>
    [RelayCommand]
    private void IrAHoy() => this.DesplazamientoPeriodo = 0;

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
        this.ActualizarLimitesEmbudo();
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
    private void ConfigurarGrafica()
    {
        this.VerGrafica = !this.VerGrafica;
        if (this.VerGrafica)
        {
            this.ActualizarEmbudo();
        }
    }

    /// <summary>Si el panel de la gráfica está abierto, la refresca con los datos actuales.</summary>
    private void RecargarEmbudoSiVisible()
    {
        if (this.VerGrafica)
        {
            this.ActualizarEmbudo();
        }
    }

    /// <summary>
    /// Embudo enviadas → respondidas → entrevistas → ofertas de los últimos 12 periodos
    /// (meses, semanas o días según elijamos). Se apoya en el historial (Eventos) para
    /// fechar cada hito con precisión.
    /// </summary>
    private void ActualizarEmbudo()
    {
        List<Solicitud> todas = this.db.Solicitudes.Include(s => s.Eventos).ToList();

        this.PeriodosEmbudo = EmbudoHelper.Calcular(
            todas,
            this.GranularidadGrafica,
            this.DesplazamientoPeriodo,
            Localizacion.CulturaActual,
            this.reloj.Hoy);
    }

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

    /// <summary>CV y carta se adjuntan y se quitan igual: sólo cambian el contenido y el nombre.</summary>
    private sealed record DescriptorAdjunto(Action<SolicitudEdicionViewModel, byte[]?, string?> Asignar);

    private static readonly DescriptorAdjunto DescriptorCv = new(
        (editor, contenido, nombre) =>
        {
            editor.CvContenido = contenido;
            editor.NombreOriginalCv = nombre;
        });

    private static readonly DescriptorAdjunto DescriptorCarta = new(
        (editor, contenido, nombre) =>
        {
            editor.CartaContenido = contenido;
            editor.NombreOriginalCarta = nombre;
        });

    [RelayCommand]
    private void AdjuntarCv() => this.AdjuntarAdjunto(DescriptorCv, Localizacion.Texto("Dialogo.SeleccionaCv"));

    [RelayCommand]
    private void AdjuntarCarta() => this.AdjuntarAdjunto(DescriptorCarta, Localizacion.Texto("Dialogo.SeleccionaCarta"));

    private void AdjuntarAdjunto(DescriptorAdjunto adjunto, string titulo)
    {
        SolicitudEdicionViewModel? editar = this.Editor;
        if (editar is null)
        {
            return;
        }

        string? origen = this.dialogo.ElegirFichero(titulo, Localizacion.Texto("Dialogo.FiltroAdjuntos"));
        if (origen is null)
        {
            return;
        }

        try
        {
            adjunto.Asignar(editar, LectorAdjuntos.Leer(origen), Path.GetFileName(origen));
        }
        catch (DocumentoDemasiadoGrandeException)
        {
            this.dialogo.Avisar(
                Localizacion.Texto("Mensaje.AdjuntoDemasiadoGrande"),
                Localizacion.Texto("Titulo.Adjunto"));
        }
        catch (Exception ex)
        {
            this.dialogo.Error(
                string.Format(Localizacion.Texto("Mensaje.NoSePudoAdjuntar"), ex.Message),
                Localizacion.Texto(Traducciones.ClaveError));
        }
    }

    [RelayCommand]
    private void QuitarCv() => this.QuitarAdjunto(DescriptorCv);

    [RelayCommand]
    private void QuitarCarta() => this.QuitarAdjunto(DescriptorCarta);

    /// <summary>Quita el documento del editor; el cambio solo llega a la base al guardar.</summary>
    private void QuitarAdjunto(DescriptorAdjunto adjunto)
    {
        if (this.Editor is null)
        {
            return;
        }

        adjunto.Asignar(this.Editor, null, null);
    }

    /// <summary>
    /// Abre el CV o la carta en el visor. Usa el contenido pendiente del editor y, si no lo hay,
    /// el guardado en la base; lo escribe en un temporal porque el visor abre ficheros. Avisa si
    /// la candidatura no tiene ese documento o si el guardado supera el límite de tamaño.
    /// </summary>
    [RelayCommand]
    private void AbrirAdjunto(TipoAdjunto? tipo)
    {
        if (this.Editor is not SolicitudEdicionViewModel edicion || tipo is not TipoAdjunto documento)
        {
            return;
        }

        bool esCv = documento == TipoAdjunto.Cv;
        byte[]? contenido = esCv ? edicion.CvContenido : edicion.CartaContenido;
        string? nombre = esCv ? edicion.NombreOriginalCv : edicion.NombreOriginalCarta;

        try
        {
            contenido ??= this.DocumentoGuardado(documento);
            if (contenido is null || string.IsNullOrWhiteSpace(nombre))
            {
                this.dialogo.Informar(
                    Localizacion.Texto("Mensaje.SinAdjuntoOYaNoExiste"),
                    Localizacion.Texto("Titulo.Adjunto"));
                return;
            }

            this.dialogo.VerAdjunto(TemporalesAdjuntos.Escribir(nombre, contenido, this.carpetaTemporales));
        }
        catch (DocumentoDemasiadoGrandeException)
        {
            this.dialogo.Avisar(
                Localizacion.Texto("Mensaje.AdjuntoGuardadoDemasiadoGrande"),
                Localizacion.Texto("Titulo.Adjunto"));
        }
        catch (Exception ex)
        {
            this.dialogo.Avisar(
                string.Format(Localizacion.Texto("Mensaje.NoSePudoAbrirFichero"), ex.Message),
                Localizacion.Texto(Traducciones.ClaveError));
        }
    }

    /// <summary>
    /// Contenido guardado del documento, proyectando solo esa columna y sin seguimiento: la fila
    /// no se necesita después y no debe quedar en el contexto. La longitud se comprueba antes de
    /// traer el BLOB y se lanza <see cref="DocumentoDemasiadoGrandeException"/> si supera el límite.
    /// </summary>
    private byte[]? DocumentoGuardado(TipoAdjunto tipo)
    {
        if (this.solicitudAbierta is not Solicitud solicitud || solicitud.Id == 0)
        {
            return null;
        }

        IQueryable<DocumentosSolicitud> fila = this.db.Set<DocumentosSolicitud>()
            .AsNoTracking()
            .Where(d => d.SolicitudId == solicitud.Id);
        int? longitud = tipo == TipoAdjunto.Cv
            ? fila.Select(d => d.Cv == null ? (int?)null : d.Cv.Length).FirstOrDefault()
            : fila.Select(d => d.Carta == null ? (int?)null : d.Carta.Length).FirstOrDefault();
        if (longitud > AdjuntosHelper.TamanoMaximoBytes)
        {
            throw new DocumentoDemasiadoGrandeException();
        }

        return tipo == TipoAdjunto.Cv
            ? fila.Select(d => d.Cv).FirstOrDefault()
            : fila.Select(d => d.Carta).FirstOrDefault();
    }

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

        this.SolicitudSeleccionada = null;
        this.Abrir(copia);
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

        if (!this.Validar())
        {
            return false;
        }

        // Validar ya ha comprobado que hay un editor válido.
        SolicitudEdicionViewModel edicionAbierta = this.Editor!;
        if (!this.AplicarCambiosDelEditor(solicitud, edicionAbierta))
        {
            return false;
        }

        bool esNueva = this.PrepararNueva(solicitud);

        if (!this.Persistir(esNueva ? solicitud : null, esNueva ? edicionAbierta : null))
        {
            // La entidad ya tiene los efectos de CambiarEstado y Reabrir: recargar el búfer
            // evita que el reintento los repita o los pise con los valores antiguos.
            // El contenido de un documento solo llega a la base al guardar, y una
            // candidatura nueva no tiene fila donde esperar: sin conservarlo, el
            // reintento guardaría el nombre sin el fichero.
            byte[]? cvPendiente = edicionAbierta.CvContenido;
            byte[]? cartaPendiente = edicionAbierta.CartaContenido;
            edicionAbierta.CargarDesde(solicitud);
            edicionAbierta.CvContenido = cvPendiente;
            edicionAbierta.CartaContenido = cartaPendiente;

            // La entidad sigue modificada en el contexto: el búfer recargado también tiene
            // cambios pendientes y salir de la candidatura debe avisar.
            edicionAbierta.ConservarCambios();

            return false;
        }

        // Se busca después de guardar: si la base no responde, el error ya lo ha contado Persistir.
        Solicitud? candidaturaRepetida = esNueva ? this.BuscarCandidaturaRepetida(solicitud) : null;
        if (candidaturaRepetida is not null)
        {
            string motivo = candidaturaRepetida.MotivoRechazo is MotivoRechazo motivoRechazo
                ? string.Format(
                    Localizacion.Texto("Mensaje.CandidaturaRepetidaMotivo"),
                    EnumHelper.Descripcion(motivoRechazo))
                : string.Empty;
            this.dialogo.Avisar(
                string.Format(
                    Localizacion.Texto("Mensaje.CandidaturaRepetida"),
                    candidaturaRepetida.FechaSolicitud.ToString("d", Localizacion.CulturaActual),
                    EnumHelper.Descripcion(candidaturaRepetida.Estado),
                    motivo),
                Localizacion.Texto("Titulo.CandidaturaRepetida"));
        }

        this.CerrarEdicion();
        return true;
    }

    /// <summary>
    /// Antes de salir de la candidatura abierta, resuelve los cambios sin guardar. Devuelve si se
    /// puede continuar con la acción pedida: sin cambios o guardados, sí; descartados, sí tras la
    /// misma limpieza que Cancelar; Cancelar, no.
    /// </summary>
    internal bool ResolverCambiosPendientes()
    {
        // Un guardado fallido deja la entidad modificada en EF aunque el búfer se haya recargado.
        if (this.Editor is null || (!this.Editor.HayCambios && !this.db.ChangeTracker.HasChanges()))
        {
            return true;
        }

        switch (this.dialogo.PreguntarGuardar(
            Localizacion.Texto("Mensaje.CambiosSinGuardar"),
            Localizacion.Texto("Titulo.CambiosSinGuardar")))
        {
            case ResultadoGuardar.Guardar:
                return this.TryGuardar();
            case ResultadoGuardar.Descartar:
                this.DescartarCambios();
                return true;
            default:
                return false;
        }
    }

    private bool AplicarCambiosDelEditor(Solicitud solicitud, SolicitudEdicionViewModel edicionSolicitud)
    {
        // La entidad manda: tras un guardado fallido ya está reabierta y el reintento
        // no debe repetir Reabrir ni pisar sus efectos con el búfer antiguo.
        bool reaperturaPendiente = solicitud.Estado.EstaCerrada() && !edicionSolicitud.Estado.EstaCerrada();
        if (reaperturaPendiente && !this.ConfirmarReapertura(solicitud, edicionSolicitud))
        {
            return false;
        }

        edicionSolicitud.AplicarA(solicitud, omitirEstado: reaperturaPendiente);
        if (reaperturaPendiente)
        {
            solicitud.Reabrir(
                edicionSolicitud.Estado,
                edicionSolicitud.NotaReapertura,
                edicionSolicitud.SeguimientoParaReapertura);
        }

        this.AplicarDocumentos(solicitud, edicionSolicitud);

        // El búfer no tiene la base: aquí se marca lo borrado para que desaparezca al guardar.
        foreach (Evento eliminado in edicionSolicitud.EventosEliminados)
        {
            this.db.Eventos.Remove(eliminado);
        }

        return true;
    }

    /// <summary>
    /// Vuelca a <c>DocumentosSolicitud</c> el contenido pendiente del editor. La fila se busca
    /// ahora y se crea si hace falta; sin contenido nuevo y sin nombre, el documento se quita.
    /// La candidatura nueva aún no tiene <c>Id</c> al aplicar el editor: su fila se escribe
    /// al guardar, ya con la clave asignada.
    /// </summary>
    private void AplicarDocumentos(Solicitud solicitud, SolicitudEdicionViewModel edicion)
    {
        if (solicitud.Id == 0)
        {
            return;
        }

        DocumentosSolicitud? documentos = this.db.Set<DocumentosSolicitud>().Find(solicitud.Id);
        if (documentos is null)
        {
            // Sin fila, solo hay algo que escribir si llega contenido nuevo.
            if (edicion.CvContenido is null && edicion.CartaContenido is null)
            {
                return;
            }

            documentos = new DocumentosSolicitud(solicitud.Id);
            this.db.Set<DocumentosSolicitud>().Add(documentos);
        }

        if (edicion.CvContenido is byte[] cv)
        {
            documentos.AsignarCv(cv);
        }
        else if (string.IsNullOrEmpty(edicion.NombreOriginalCv))
        {
            documentos.QuitarCv();
        }

        if (edicion.CartaContenido is byte[] carta)
        {
            documentos.AsignarCarta(carta);
        }
        else if (string.IsNullOrEmpty(edicion.NombreOriginalCarta))
        {
            documentos.QuitarCarta();
        }
    }

    private bool ConfirmarReapertura(Solicitud solicitud, SolicitudEdicionViewModel edicion)
    {
        string fechaCierre = solicitud.FechaCierre?.ToString("d", Localizacion.CulturaActual)
            ?? Localizacion.Texto("Mensaje.SinFechaCierre");
        string motivoCierre = solicitud.MotivoRechazo is MotivoRechazo motivo
            ? EnumHelper.Descripcion(motivo)
            : Localizacion.Texto("Mensaje.SinMotivoCierre");
        // La validación de la reapertura exige nota, así que aquí no es null.
        string nota = edicion.NotaReapertura!.Trim();
        string claveMensaje = solicitud.Estado == EstadoSolicitud.OfertaAceptada
            ? "Mensaje.ConfirmarReaperturaOfertaAceptada"
            : "Mensaje.ConfirmarReapertura";
        string mensaje = string.Format(
            Localizacion.Texto(claveMensaje),
            EnumHelper.Descripcion(solicitud.Estado),
            fechaCierre,
            motivoCierre,
            EnumHelper.Descripcion(edicion.Estado),
            nota);

        return this.dialogo.Confirmar(mensaje, Localizacion.Texto("Titulo.ConfirmarReapertura"));
    }

    /// <summary>Comprueba lo mínimo para guardar; si falta algo, avisa y deja el panel abierto.</summary>
    private bool Validar()
    {
        if (this.Editor?.Validar() == true)
        {
            return true;
        }

        this.dialogo.Avisar(
            Localizacion.Texto("Mensaje.FaltanDatos"),
            Localizacion.Texto("Titulo.FaltanDatos"));
        return false;
    }

    /// <summary>
    /// Propone el seguimiento y, si la candidatura es nueva, la añade con su primer hito.
    /// Devuelve si era nueva.
    /// </summary>
    private bool PrepararNueva(Solicitud solicitud)
    {
        // Si el proceso sigue abierto y no se ha fijado cuando tocaria volver a
        // escribir, proponemos +7 dias desde el envio.
        solicitud.ProponerSeguimiento();

        if (solicitud.Id != 0)
        {
            return false;
        }

        this.db.Solicitudes.Add(solicitud);

        solicitud.RegistrarEnvio(Traducciones.Texto("Evento.CandidaturaEnviada"));
        return true;
    }

    private Solicitud? BuscarCandidaturaRepetida(Solicitud solicitud)
    {
        string empresa = TextoHelper.NormalizarBusqueda(solicitud.Empresa.Trim());
        string puesto = TextoHelper.NormalizarBusqueda(solicitud.Puesto.Trim());

        // SQLite no ignora tildes, así que la comparación normalizada va en memoria. Se consulta sin
        // seguimiento porque el aviso no puede depender de lo que Recargar haya dejado cargado, y se
        // descarta la propia candidatura, que ya está en la base cuando se llama a este método.
        return this.db.Solicitudes
            .AsNoTracking()
            .OrderByDescending(anterior => anterior.FechaSolicitud)
            .ThenByDescending(anterior => anterior.Id)
            .AsEnumerable()
            .FirstOrDefault(anterior =>
                anterior.Id != solicitud.Id
                && TextoHelper.NormalizarBusqueda(anterior.Empresa.Trim()) == empresa
                && TextoHelper.NormalizarBusqueda(anterior.Puesto.Trim()) == puesto);
    }

    /// <summary>Escribe los cambios; si la base falla, avisa y deja el panel abierto.</summary>
    private bool Persistir(Solicitud? candidaturaNueva = null, SolicitudEdicionViewModel? edicion = null)
    {
        try
        {
            this.db.SaveChanges();

            // La candidatura nueva recibe su Id en este primer guardado: sus documentos
            // se escriben justo después, ya con la clave a la que apuntar.
            if (candidaturaNueva is not null
                && edicion is not null
                && (edicion.CvContenido is not null || edicion.CartaContenido is not null))
            {
                this.AplicarDocumentos(candidaturaNueva, edicion);
                this.db.SaveChanges();
            }

            return true;
        }
        catch (Exception ex)
        {
            this.dialogo.Error(
                string.Format(Localizacion.Texto("Mensaje.NoSePudoGuardar"), ex.Message),
                Localizacion.Texto(Traducciones.ClaveError));
            return false;
        }
    }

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

        this.DescartarCambios();

        this.Abrir(null);
        this.SolicitudSeleccionada = null;
        this.Recargar();
    }

    /// <summary>
    /// Tira los cambios del búfer y desengancha lo que EF tenía en seguimiento, para que la
    /// próxima consulta vuelva a leer de la base.
    /// </summary>
    private void DescartarCambios() => this.db.ChangeTracker.Clear();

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
        char actual = PreferenciaCsv.LeerDe(this.rutaPreferenciaCsv) ?? PreferenciaCsv.PorDefecto;
        char? separador = this.dialogo.ElegirSeparadorCsv(actual);

        if (separador is null)
        {
            return;
        }

        PreferenciaCsv.GuardarEn(this.rutaPreferenciaCsv, separador.Value);

        string? destino = this.dialogo.ElegirDestino(
            Localizacion.Texto("Dialogo.ExportarCandidaturas"),
            "CSV (*.csv)|*.csv",
            $"solicitudes-{this.reloj.Hoy:yyyy-MM-dd}.csv");

        if (destino is null)
        {
            return;
        }

        if (!this.TryEscribirCsv(destino, out Exception? error, separador.Value))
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
    /// Copia la base entera (candidaturas y documentos) al fichero que elija el usuario. Primero
    /// resuelve lo editado: una copia hecha antes de guardar no llevaría los últimos cambios.
    /// </summary>
    [RelayCommand]
    private void CopiaSeguridad()
    {
        this.PanelGuardarAbierto = false;

        if (!this.ResolverCambiosPendientes())
        {
            return;
        }

        string? destino = this.dialogo.ElegirDestino(
            Localizacion.Texto("Titulo.CopiaSeguridad"),
            "SQLite (*.db)|*.db",
            $"solicitudes-{this.reloj.Hoy:yyyy-MM-dd}.db");

        if (destino is null)
        {
            return;
        }

        try
        {
            CopiaSeguridadDb.Copiar(this.db.Ruta, destino);
        }
        catch (Exception ex)
        {
            this.dialogo.Error(
                string.Format(Localizacion.Texto("Mensaje.NoSePudoCopiarBase"), ex.Message),
                Localizacion.Texto(Traducciones.ClaveError));
            return;
        }

        this.dialogo.Informar(
            string.Format(Localizacion.Texto("Mensaje.CopiaSeguridadGuardada"), destino),
            Localizacion.Texto("Titulo.CopiaSeguridad"));
    }

    /// <summary>
    /// Escribe el CSV. Devuelve <c>false</c> y el fallo en <paramref name="error"/> si no se pudo
    /// escribir, para que el comando avise sin lanzar.
    /// </summary>
    internal bool TryEscribirCsv(string ruta, out Exception? error, char separador = PreferenciaCsv.PorDefecto)
    {
        try
        {
            File.WriteAllText(ruta, this.ConstruirCsv(separador), new UTF8Encoding(true));
            error = null;
            return true;
        }
        catch (Exception ex)
        {
            error = ex;
            return false;
        }
    }

    internal string ConstruirCsv(char separador = PreferenciaCsv.PorDefecto) =>
        CsvExportador.Construir(
            this.db.Solicitudes
                .OrderByDescending(x => x.FechaSolicitud)
                .ThenByDescending(x => x.Id)
                .ToList(),
            separador);
}
