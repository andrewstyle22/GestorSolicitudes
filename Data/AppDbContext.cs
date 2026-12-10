namespace GestorSolicitudes.Data;

using System.IO;
using GestorSolicitudes.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public DbSet<Solicitud> Solicitudes => this.Set<Solicitud>();

    public DbSet<Evento> Eventos => this.Set<Evento>();

    public DbSet<Reapertura> Reaperturas => this.Set<Reapertura>();

    /// <summary>
    /// Gets %APPDATA%\GestorSolicitudes\solicitudes.db — fuera de la carpeta del ejecutable,
    /// para que recompilar o mover la app no se lleve los datos por delante.
    /// </summary>
    public static string RutaBaseDatos { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "GestorSolicitudes",
        "solicitudes.db");

    /// <summary>
    /// Cadena de conexión de una base concreta. El builder escapa rutas con ';' o comillas
    /// que romperían la cadena.
    /// </summary>
    internal static string CadenaConexion(string ruta)
        => new SqliteConnectionStringBuilder { DataSource = ruta }.ToString();

    private readonly string rutaBaseDatos;

    public AppDbContext()
        : this(RutaBaseDatos)
    {
    }

    /// <summary>Apunta a una base de datos concreta (p. ej. una temporal, en los tests).</summary>
    public AppDbContext(string rutaBaseDatos)
    {
        this.rutaBaseDatos = rutaBaseDatos;
    }

    /// <summary>Ruta del fichero de este contexto; la de los tests es temporal.</summary>
    internal string Ruta => this.rutaBaseDatos;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var carpeta = Path.GetDirectoryName(this.rutaBaseDatos);
        if (!string.IsNullOrEmpty(carpeta))
        {
            Directory.CreateDirectory(carpeta);
        }

        optionsBuilder.UseSqlite(CadenaConexion(this.rutaBaseDatos));
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Solicitud>(entidad =>
        {
            entidad.Property(s => s.Empresa).IsRequired();
            entidad.Property(s => s.Puesto).IsRequired();
            // Id no tiene setter: EF lo escribe en el campo de respaldo al insertar.
            entidad.Property(s => s.Id).UsePropertyAccessMode(PropertyAccessMode.Field);
            entidad.Property(s => s.FechaReapertura)
                .HasField("fechaReapertura")
                .UsePropertyAccessMode(PropertyAccessMode.Field);
            entidad.HasIndex(s => s.Empresa);
            entidad.HasIndex(s => s.FechaSolicitud);

            entidad.HasMany(s => s.Eventos)
                   .WithOne(e => e.Solicitud!)
                   .HasForeignKey(e => e.SolicitudId)
                   .OnDelete(DeleteBehavior.Cascade);
            entidad.HasMany(s => s.Reaperturas)
                   .WithOne(r => r.Solicitud!)
                   .HasForeignKey(r => r.SolicitudId)
                   .OnDelete(DeleteBehavior.Cascade);
        });

        // Documentos en tabla aparte, sin navegación desde Solicitud: nada los carga al
        // leer candidaturas. La clave es la propia clave foránea y se borran en cascada.
        modelBuilder.Entity<DocumentosSolicitud>(entidad =>
        {
            entidad.HasKey(d => d.SolicitudId);
            entidad.HasOne<Solicitud>()
                   .WithOne()
                   .HasForeignKey<DocumentosSolicitud>(d => d.SolicitudId)
                   .OnDelete(DeleteBehavior.Cascade);
        });

        // Evento se muta por Actualizar, no por setter público: EF lee y escribe sus
        // propiedades por el campo de respaldo, no por la propiedad.
        modelBuilder.Entity<Evento>().UsePropertyAccessMode(PropertyAccessMode.Field);
        modelBuilder.Entity<Reapertura>().UsePropertyAccessMode(PropertyAccessMode.Field);

        base.OnModelCreating(modelBuilder);
    }
}
