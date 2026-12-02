namespace GestorSolicitudes.Tests;

using GestorSolicitudes.Infrastructure;

/// <summary>El reloj lee el día del proveedor y lo entrega como fecha sin hora.</summary>
public class RelojTests
{
    [Fact]
    public void Hoy_DevuelveLaFechaDelProveedorSinHoraYComoUnspecified()
    {
        var reloj = new Reloj(new RelojFijo(2026, 12, 2));

        Assert.Equal(new DateTime(2026, 12, 2, 0, 0, 0, DateTimeKind.Unspecified), reloj.Hoy);
        Assert.Equal(TimeSpan.Zero, reloj.Hoy.TimeOfDay);
        Assert.Equal(DateTimeKind.Unspecified, reloj.Hoy.Kind);
    }

    [Fact]
    public void SinProveedor_UsaElDelSistema() =>
        Assert.Same(TimeProvider.System, new Reloj().Proveedor);
}
