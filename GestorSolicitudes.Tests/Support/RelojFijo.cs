namespace GestorSolicitudes.Tests;

/// <summary>Proveedor de tiempo con una fecha fija en UTC, para tests deterministas.</summary>
internal sealed class RelojFijo : TimeProvider
{
    private readonly DateTime hoy;

    public RelojFijo(int anio, int mes, int dia) =>
        this.hoy = new DateTime(anio, mes, dia, 0, 0, 0, DateTimeKind.Unspecified);

    public DateTime Hoy => this.hoy;

    public override TimeZoneInfo LocalTimeZone => TimeZoneInfo.Utc;

    public override DateTimeOffset GetUtcNow() => new(this.hoy, TimeSpan.Zero);
}
