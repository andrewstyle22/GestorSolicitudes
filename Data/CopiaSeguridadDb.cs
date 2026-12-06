namespace GestorSolicitudes.Data;

using Microsoft.Data.Sqlite;

/// <summary>
/// Copia la base a un fichero elegido por el usuario. Usa el respaldo de SQLite en vez de copiar
/// el fichero a pelo: la app mantiene la conexión abierta y una copia directa podría quedar a
/// medias o llevarse el diario sin consolidar.
/// </summary>
internal static class CopiaSeguridadDb
{
    /// <summary>Copia <paramref name="origen"/> en <paramref name="destino"/>; lanza si no puede.</summary>
    public static void Copiar(string origen, string destino)
    {
        using var origenConexion = new SqliteConnection(AppDbContext.CadenaConexion(origen));
        using var destinoConexion = new SqliteConnection(AppDbContext.CadenaConexion(destino));
        origenConexion.Open();
        destinoConexion.Open();
        origenConexion.BackupDatabase(destinoConexion);
    }
}
