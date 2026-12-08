namespace GestorSolicitudes.Tests;

using System.Globalization;
using GestorSolicitudes.Helpers;
using GestorSolicitudes.Models;

public class EmbudoHelperTests
{
    [Fact]
    public void EtiquetaDePeriodo_UsaLaCulturaQueRecibeYNoLaDelHilo()
    {
        var inicio = new DateTime(2024, 5, 1, 0, 0, 0, DateTimeKind.Unspecified);
        CultureInfo ingles = CultureInfo.GetCultureInfo("en-US");

        Assert.Equal(
            inicio.ToString("MMM yyyy", ingles),
            EmbudoHelper.EtiquetaDePeriodo(inicio, GranularidadEmbudo.Mes, ingles));
    }

    [Fact]
    public void EnviadaEnRango_ReconoceElHitoDeEnvioDentroDelMes()
    {
        var conHito = new SolicitudBuilder()
            .ConEventos(new Evento(new DateTime(2026, 2, 10, 0, 0, 0, DateTimeKind.Unspecified), TipoEvento.SolicitudEnviada, string.Empty))
            .Construir();

        Assert.True(EmbudoHelper.EnviadaEnRango(conHito, new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Unspecified)));
    }

    [Fact]
    public void EnviadaEnRango_ReconoceLaFechaLibroCuandoNoHayHito()
    {
        var sinHito = new SolicitudBuilder().ConFechaSolicitud(new DateTime(2026, 2, 15, 0, 0, 0, DateTimeKind.Unspecified)).Construir();

        Assert.True(EmbudoHelper.EnviadaEnRango(sinHito, new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Unspecified)));
    }

    [Fact]
    public void EnviadaEnRango_DescartaFueraDelMesYConHitoFueraDelMes()
    {
        var fueraDeRango = new SolicitudBuilder().ConFechaSolicitud(new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Unspecified)).Construir();

        Assert.False(EmbudoHelper.EnviadaEnRango(fueraDeRango, new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Unspecified)));

        var hitoFuera = new SolicitudBuilder()
            .ConFechaSolicitud(new DateTime(2026, 1, 15, 0, 0, 0, DateTimeKind.Unspecified))
            .ConEventos(new Evento(new DateTime(2026, 1, 20, 0, 0, 0, DateTimeKind.Unspecified), TipoEvento.SolicitudEnviada, string.Empty))
            .Construir();

        Assert.False(EmbudoHelper.EnviadaEnRango(hitoFuera, new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Unspecified)));
    }

    [Fact]
    public void CalcularPeriodos_UsaLaFechaQueRecibeYNoLaDelSistema()
    {
        List<DateTime> meses = EmbudoHelper.CalcularPeriodos(
            GranularidadEmbudo.Mes,
            0,
            new DateTime(2026, 3, 15, 0, 0, 0, DateTimeKind.Unspecified));

        Assert.Equal(12, meses.Count);
        Assert.Equal(new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Unspecified), meses[^1]);
    }

    [Fact]
    public void EmbudoPeriodo_AlturasSonPorcentajeDelMaximo()
    {
        var mes = new EmbudoPeriodo("Enero", 2, 4, 6, 8);
        Assert.Equal(25.0, mes.AlturaEnviadas);
        Assert.Equal(50.0, mes.AlturaRespondidas);
        Assert.Equal(75.0, mes.AlturaEntrevistas);
        Assert.Equal(100.0, mes.AlturaOfertas);
    }

    [Fact]
    public void EmbudoPeriodo_ConTodoACeroLasAlturasSonCero()
    {
        var mes = new EmbudoPeriodo("Enero", 0, 0, 0, 0);
        Assert.Equal(0.0, mes.AlturaEnviadas);
        Assert.Equal(0.0, mes.AlturaRespondidas);
        Assert.Equal(0.0, mes.AlturaEntrevistas);
        Assert.Equal(0.0, mes.AlturaOfertas);
    }
}
