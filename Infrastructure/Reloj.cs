namespace GestorSolicitudes.Infrastructure;

/// <summary>
/// Único punto de lectura del día. Envuelve <see cref="TimeProvider"/> para que los tests
/// puedan fijar la fecha y <see cref="Hoy"/> devuelve la fecha sin hora y con
/// <see cref="DateTimeKind.Unspecified"/>, que es lo que guarda SQLite y entrega el DatePicker.
/// </summary>
public sealed class Reloj
{
    private readonly TimeProvider proveedor;

    public Reloj(TimeProvider? proveedor = null) => this.proveedor = proveedor ?? TimeProvider.System;

    public TimeProvider Proveedor => this.proveedor;

    public DateTime Hoy => DateTime.SpecifyKind(this.proveedor.GetLocalNow().Date, DateTimeKind.Unspecified);
}
