namespace GestorSolicitudes.ViewModels;

using CommunityToolkit.Mvvm.ComponentModel;
using GestorSolicitudes.Data;
using GestorSolicitudes.Helpers;
using GestorSolicitudes.Infrastructure;
using GestorSolicitudes.Models;
using Microsoft.EntityFrameworkCore;

internal sealed partial class EmbudoViewModel : ObservableObject
{
    private readonly AppDbContext db;
    private readonly Reloj reloj;

    internal EmbudoViewModel(AppDbContext db, Reloj reloj)
    {
        this.db = db;
        this.reloj = reloj;
    }

    [ObservableProperty]
    private IReadOnlyList<EnumItem> granularidadesEmbudo = Array.Empty<EnumItem>();

    [ObservableProperty]
    private bool verGrafica;

    [ObservableProperty]
    private IReadOnlyList<EmbudoPeriodo> periodosEmbudo = [];

    private GranularidadEmbudo granularidadGrafica = GranularidadEmbudo.Mes;

    public GranularidadEmbudo GranularidadGrafica
    {
        get => this.granularidadGrafica;
        set
        {
            if (this.SetProperty(ref this.granularidadGrafica, value))
            {
                this.OnPropertyChanged(nameof(this.TituloGrafica));
                this.ActualizarLimites();
                this.RecargarSiVisible();
            }
        }
    }

    private EnumItem? granularidadEmbudoItem;

    /// <summary>
    /// El desplegable enlaza SelectedItem porque la lista se reconstruye al cambiar de idioma;
    /// el null transitorio que envía el ComboBox no cambia la granularidad.
    /// </summary>
    public EnumItem? GranularidadEmbudoItem
    {
        get => this.granularidadEmbudoItem;
        set
        {
            this.granularidadEmbudoItem = value;
            this.OnPropertyChanged();

            if (value?.Valor is GranularidadEmbudo granularidad)
            {
                this.GranularidadGrafica = granularidad;
            }
        }
    }

    private int desplazamientoPeriodo;

    public int DesplazamientoPeriodo
    {
        get => this.desplazamientoPeriodo;
        set
        {
            if (this.SetProperty(ref this.desplazamientoPeriodo, value))
            {
                this.PuedeAvanzarPeriodo = value > 0;
                this.ActualizarLimites();
                this.RecargarSiVisible();
            }
        }
    }

    [ObservableProperty]
    private bool puedeAvanzarPeriodo;

    [ObservableProperty]
    private bool puedeRetrocederPeriodo = true;

    public string TituloGrafica => string.Format(
        Localizacion.CulturaActual,
        Localizacion.Texto("Grafica.Titulo"),
        TextoTitulo(this.GranularidadGrafica));

    internal void RefrescarItemGranularidad()
    {
        GranularidadEmbudo granularidad = this.GranularidadGrafica;
        this.GranularidadEmbudoItem = this.GranularidadesEmbudo.FirstOrDefault(i => Equals(i.Valor, granularidad))
            ?? this.GranularidadesEmbudo[0];
    }

    /// <summary>El límite inferior es la primera solicitud; una base vacía permite retroceder.</summary>
    internal void ActualizarLimites()
    {
        DateTime? primera = this.db.Solicitudes.Min(s => (DateTime?)s.FechaSolicitud);

        this.PuedeRetrocederPeriodo = primera is not DateTime suelo
            || EmbudoHelper.CalcularPeriodos(this.GranularidadGrafica, this.DesplazamientoPeriodo + 1, this.reloj.Hoy)[^1]
                >= EmbudoHelper.InicioDePeriodo(suelo, this.GranularidadGrafica);
    }

    internal void ConfigurarGrafica()
    {
        this.VerGrafica = !this.VerGrafica;
        if (this.VerGrafica)
        {
            this.Actualizar();
        }
    }

    internal void RecargarSiVisible()
    {
        if (this.VerGrafica)
        {
            this.Actualizar();
        }
    }

    internal void PeriodoAnterior()
    {
        if (this.PuedeRetrocederPeriodo)
        {
            this.DesplazamientoPeriodo++;
        }
    }

    internal void PeriodoSiguiente() => this.DesplazamientoPeriodo = Math.Max(0, this.DesplazamientoPeriodo - 1);

    internal void IrAHoy() => this.DesplazamientoPeriodo = 0;

    /// <summary>Calcula los doce periodos usando los hitos persistidos del historial.</summary>
    private void Actualizar()
    {
        List<Solicitud> todas = this.db.Solicitudes.Include(s => s.Eventos).ToList();

        this.PeriodosEmbudo = EmbudoHelper.Calcular(
            todas,
            this.GranularidadGrafica,
            this.DesplazamientoPeriodo,
            Localizacion.CulturaActual,
            this.reloj.Hoy);
    }

    private static string TextoTitulo(GranularidadEmbudo granularidad) => granularidad switch
    {
        GranularidadEmbudo.Semana => Localizacion.Texto("Grafica.TituloSemana"),
        GranularidadEmbudo.Dia => Localizacion.Texto("Grafica.TituloDia"),
        _ => Localizacion.Texto("Grafica.TituloMes"),
    };
}
