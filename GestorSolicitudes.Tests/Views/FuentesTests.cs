namespace GestorSolicitudes.Tests;

using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using GestorSolicitudes.ViewModels;

/// <summary>
/// Reglas que cruzan los ficheros fuente con el código. Una clave de traducción mal escrita
/// o una columna sin su x:Name no rompen la compilación, pero se ven en crudo en la UI.
/// Se leen los ficheros como texto porque en WPF solo puede existir una Application por
/// AppDomain, así que no se puede abrir la ventana en un test más.
/// </summary>
/// <remarks>
/// Límites conocidos: busca claves con expresiones regulares, así que no ve las que se
/// componen en tiempo de ejecución; clasifica los ViewModels por el texto de su namespace y
/// depende de la ruta del repositorio. Lo que se pueda comprobar con comportamiento
/// (PestanasTests, ColumnasTests, ConvertidorTests) vive en esos tests, no aquí.
/// </remarks>
public partial class FuentesTests
{
    private static readonly string Raiz = RaizDelProyecto();

    private static readonly string[] CamposNumericos =
    [
        "Editor.SalarioMin",
        "Editor.SalarioMax",
        "Editor.PretensionSalarial",
    ];

    private static readonly string[] FicherosDelEditor =
    [
        "MainWindow.xaml",
        "PestanaOferta.xaml",
        "PestanaSeguimiento.xaml",
    ];

    private static readonly string[] CarpetasDeCapa =
    [
        "Models",
        "Data",
        "Helpers",
        "Infrastructure",
        "Converters",
        "ViewModels",
        "Views",
    ];

    [Fact]
    public void LosCamposDeTextoEscribenEnElBuferConCadaPulsacion()
    {
        // El texto se vuelca al búfer sin esperar a perder el foco: si no, Ctrl+S y cerrar
        // se llevan lo último escrito. Los salarios siguen en LostFocus para no validar
        // números a medio escribir.
        List<XElement> cajas = FicherosDelEditor
            .SelectMany(nombre => XDocument.Load(Path.Combine(Raiz, "Views", nombre)).Descendants())
            .Where(e => e.Name.LocalName == "TextBox"
                && ((string?)e.Attribute("Text"))?.StartsWith("{Binding Editor.", StringComparison.Ordinal) == true)
            .ToList();

        bool EsSalario(XElement caja) => CamposNumericos.Any(campo =>
            ((string?)caja.Attribute("Text"))!.StartsWith("{Binding " + campo, StringComparison.Ordinal));

        Assert.NotEmpty(cajas);
        Assert.All(
            cajas.Where(caja => !EsSalario(caja)),
            caja => Assert.Contains("UpdateSourceTrigger=PropertyChanged", (string?)caja.Attribute("Text")));
        Assert.All(
            cajas.Where(EsSalario),
            caja => Assert.DoesNotContain("UpdateSourceTrigger", (string?)caja.Attribute("Text")));
    }

    [Fact]
    public void LosAtajosYElCierreConfirmanLaEdicionPendiente()
    {
        // Salarios y fechas se vuelcan al búfer al perder el foco: los atajos y el cierre
        // tienen que llevarlo antes a la ventana. Un KeyBinding guardaría sin ese valor.
        string codeBehind = File.ReadAllText(Path.Combine(Raiz, "Views", "MainWindow.xaml.cs"));

        Assert.DoesNotContain("new KeyBinding", codeBehind);

        string atajos = codeBehind[codeBehind.IndexOf("private void Atajos_PreviewKeyDown", StringComparison.Ordinal)..];
        Assert.True(
            atajos.IndexOf("this.VolcarEdicionPendiente();", StringComparison.Ordinal)
                < atajos.IndexOf("comando.Execute(null);", StringComparison.Ordinal),
            "El atajo debe volcar la edición pendiente antes de ejecutar el comando.");

        string cierre = codeBehind[codeBehind.IndexOf("protected override void OnClosing", StringComparison.Ordinal)..];
        Assert.True(
            cierre.IndexOf("this.VolcarEdicionPendiente();", StringComparison.Ordinal)
                < cierre.IndexOf("this.vm.ResolverCambiosPendientes()", StringComparison.Ordinal),
            "OnClosing debe volcar la edición pendiente antes de preguntar.");
    }

    [Fact]
    public void LasClavesDeTextoUsadasEstanDefinidas()
    {
        List<string> usadas = ClavesUsadas();

        Assert.NotEmpty(usadas);
        foreach (string clave in usadas)
        {
            Assert.True(Localizacion.Contiene(clave), $"La clave '{clave}' se usa pero no está en los diccionarios.");
        }
    }

    [Fact]
    public void LasColumnasOcultablesSonColumnasDelXamlConSuClave()
    {
        List<string> nombres = NombresDeColumna();

        Assert.Equal(6, ColumnasViewModel.ColumnasOcultables.Length);
        foreach ((string columna, string clave) in ColumnasViewModel.ColumnasOcultables)
        {
            Assert.Contains(columna, nombres);
            Assert.True(Localizacion.Contiene(clave), $"Falta la clave {clave}.");
        }
    }

    [Fact]
    public void CadaColumnaOcultableTieneSuCasoEnElMapaDeLaVentana()
    {
        // El code-behind traduce el nombre de la columna a su DataGridColumn con un switch.
        // Si se renombra una columna o se mapea a otra, la casilla deja de ocultarla.
        string codeBehind = File.ReadAllText(Path.Combine(Raiz, "Views", "MainWindow.xaml.cs"));

        foreach ((string columna, _) in ColumnasViewModel.ColumnasOcultables)
        {
            Assert.Contains($"\"{columna}\" => this.{columna}", codeBehind);
        }
    }

    [Fact]
    public void LaInsigniaDeReaperturaSeVeSoloSiFueReabiertaYTraeLaFecha()
    {
        // La insignia va en la celda del estado: si se pierde el binding, la reapertura
        // deja de distinguirse en la tabla sin que falle nada al compilar.
        XElement columnaEstado = Columnas().Single(c => c
            .Descendants()
            .Any(e => (string?)e.Attribute("Text") == "{DynamicResource Columna.Estado}"));

        XElement insignia = columnaEstado.Descendants().Single(e => (string?)e.Attribute("Text") == "↻");

        Assert.Contains("FueReabierta", (string?)insignia.Attribute("Visibility"));
        Assert.Contains("BooleanoAVisibilidad", (string?)insignia.Attribute("Visibility"));
        Assert.Contains(
            insignia.Descendants(),
            e => ((string?)e.Attribute("Text"))?.Contains("FechaReapertura") == true);
    }

    [Fact]
    public void LaColumnaDiasMuestraElTotalDesdeElEnvioYLaFechaDeReapertura()
    {
        // El contador se reinicia al reabrir; el total y la fecha de la reapertura
        // viven en el tooltip de la celda. Sin estos bindings se pierden sin fallar.
        XNamespace x = "http://schemas.microsoft.com/winfx/2006/xaml";
        XElement columnaDias = Columnas().Single(c => (string?)c.Attribute(x + "Name") == "Dias");

        XElement tooltip = columnaDias.Descendants().Single(e => e.Name.LocalName == "TextBlock.ToolTip");
        XElement fecha = tooltip
            .Descendants()
            .Single(e => e.Name.LocalName == "TextBlock"
                && e.Descendants().Any(r => ((string?)r.Attribute("Text"))?.Contains("FechaReapertura") == true));

        Assert.Contains(
            tooltip.Descendants(),
            e => ((string?)e.Attribute("Text"))?.Contains("DiasDesdeSolicitud") == true);
        Assert.Contains("FueReabierta", (string?)fecha.Attribute("Visibility"));
        Assert.Contains("BooleanoAVisibilidad", (string?)fecha.Attribute("Visibility"));
    }

    [Fact]
    public void LaFilaReabiertaLlevaBordeIzquierdoMagentaSinPintarElFondo()
    {
        // El magenta va en el borde y no en el fondo: el fondo ámbar de seguimiento
        // pendiente tiene que seguir viéndose en una fila reabierta.
        XElement estilo = XDocument.Load(Path.Combine(Raiz, "Views", "MainWindow.xaml"))
            .Descendants()
            .Single(e => e.Name.LocalName == "DataGrid.RowStyle")
            .Descendants()
            .Single(e => e.Name.LocalName == "Style");

        XElement disparador = estilo
            .Descendants()
            .Single(e => e.Name.LocalName == "DataTrigger"
                && ((string?)e.Attribute("Binding"))?.Contains("FueReabierta") == true);

        Dictionary<string, string?> setters = disparador
            .Descendants()
            .Where(e => e.Name.LocalName == "Setter")
            .ToDictionary(
                e => (string)e.Attribute("Property")!,
                e => (string?)e.Attribute("Value"));

        Assert.Equal("True", (string?)disparador.Attribute("Value"));
        Assert.Equal("#DB2777", setters["BorderBrush"]);
        Assert.Equal("3,0,0,0", setters["BorderThickness"]);
        Assert.False(setters.ContainsKey("Background"));
    }

    [Fact]
    public void ElFiltroDeReabiertasEstaEnLaBarraYEnlazaSuPropiedad()
    {
        // Un binding mal escrito no rompe la compilación: la casilla existiría pero no filtraría.
        XElement casilla = XDocument.Load(Path.Combine(Raiz, "Views", "MainWindow.xaml"))
            .Descendants()
            .Single(e => e.Name.LocalName == "CheckBox"
                && ((string?)e.Attribute("Content"))?.Contains("Filtro.Reabiertas") == true);

        Assert.Contains("SoloReabiertas", (string?)casilla.Attribute("IsChecked"));
    }

    [Fact]
    public void NingunaColumnaSustituyeElEstiloDeLaCabecera()
    {
        // Un HeaderStyle propio sustituye al ColumnHeaderStyle del DataGrid en vez de
        // heredarlo, y esa columna se queda sin el fondo de la cabecera (le pasó a "Días").
        List<XElement> conEstilo = Columnas().Where(c => c.Attribute("HeaderStyle") is not null).ToList();

        Assert.Empty(conEstilo);
    }

    [Fact]
    public void LasClavesDeRecursosNoPisanLasDeTraduccion()
    {
        // Un recurso de App.xaml con la misma clave que un texto hace que el
        // {DynamicResource} de un TextBlock reciba el pincel y reviente al pintar.
        XNamespace x = "http://schemas.microsoft.com/winfx/2006/xaml";
        List<string> claves = XDocument.Load(Path.Combine(Raiz, "App.xaml"))
            .Descendants()
            .Select(e => (string?)e.Attribute(x + "Key"))
            .Where(clave => clave is not null)
            .Select(clave => clave!)
            .ToList();

        Assert.NotEmpty(claves);
        foreach (string clave in claves)
        {
            Assert.False(Localizacion.Contiene(clave), $"El recurso '{clave}' pisa la clave de texto del mismo nombre.");
        }
    }

    [Fact]
    public void NingunFicheroDeTextoTieneCaracteresDeReemplazo()
    {
        IEnumerable<string> ficheros = FicherosDeCodigo()
            .Concat(FicherosDeXaml())
            .Concat(FicherosDeTest());

        foreach (string fichero in ficheros)
        {
            Assert.DoesNotContain("\uFFFD", File.ReadAllText(fichero));
        }
    }

    [Fact]
    public void LosFicherosFuenteEstanEnUtf8()
    {
        // File.ReadAllText sustituye los bytes inválidos por U+FFFD sin avisar; decodificar en
        // modo estricto es lo que distingue "está en UTF-8" de "se pudo leer".
        var estricto = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);
        IEnumerable<string> ficheros = FicherosDeCodigo()
            .Concat(FicherosDeXaml())
            .Concat(FicherosDeTest());

        foreach (string fichero in ficheros)
        {
            Exception? error = Record.Exception(() => estricto.GetString(File.ReadAllBytes(fichero)));
            Assert.True(error is null, $"{Path.GetFileName(fichero)} no está en UTF-8: {error?.Message}");
        }
    }

    [Fact]
    public void LasColumnasDeTextoCompartenElEstiloDeCelda()
    {
        // Las columnas de texto leen de EstiloCelda (o de un derivado con BasedOn);
        // un estilo incrustado por columna vuelve a desincronizar márgenes y recortes.
        List<XElement> deTexto = Columnas().Where(c => c.Name.LocalName == "DataGridTextColumn").ToList();

        Assert.NotEmpty(deTexto);
        Assert.All(deTexto, c => Assert.NotNull(c.Attribute("ElementStyle")));
        Assert.DoesNotContain(
            Columnas(),
            c => c.Descendants().Any(e => e.Name.LocalName == "DataGridTextColumn.ElementStyle"));
    }

    [Fact]
    public void LosViewModelsNoUsanWpfDirectamente()
    {
        string[] prohibidos = { "MessageBox.", "OpenFileDialog", "SaveFileDialog", "Process.Start" };

        foreach (string fichero in FicherosDelModeloDeVista())
        {
            string texto = File.ReadAllText(fichero);
            foreach (string prohibido in prohibidos)
            {
                Assert.False(
                    texto.Contains(prohibido),
                    $"{Path.GetFileName(fichero)} usa '{prohibido}': los diálogos van por IDialogoService.");
            }
        }
    }

    [Fact]
    public void LosBotonesDeCerrarExplicanQueHacen()
    {
        // Un «✕» no dice nada ni en voz alta ni al pasar el ratón: la acción va en el ToolTip
        // y en AutomationProperties.Name, como en las flechas de paginación.
        List<XElement> cruces = FicherosDeXaml()
            .SelectMany(f => XDocument.Load(f).Descendants())
            .Where(e => e.Name.LocalName == "Button" && (string?)e.Attribute("Content") == "✕")
            .ToList();

        Assert.NotEmpty(cruces);
        foreach (XElement boton in cruces)
        {
            Assert.NotNull(boton.Attribute("ToolTip"));
            Assert.NotNull(boton.Attribute("AutomationProperties.Name"));
        }
    }

    [Fact]
    public void TodosLosXamlDeViewsSeDeclaranComoPaginaEnElCsproj()
    {
        // Un XAML sin <Page> no se compila a BAML y la app revienta buscando el recurso.
        string csproj = File.ReadAllText(Path.Combine(Raiz, "GestorSolicitudes.csproj"));

        foreach (string xaml in Directory.EnumerateFiles(Path.Combine(Raiz, "Views"), "*.xaml"))
        {
            string nombre = Path.GetFileName(xaml);
            Assert.Contains($"<Page Include=\"Views\\{nombre}\">", csproj);
        }
    }

    [Fact]
    public void LaVentanaDelSeparadorCsvOfreceLosTresSeparadoresYAceptarYCancelar()
    {
        XNamespace x = "http://schemas.microsoft.com/winfx/2006/xaml";
        List<XElement> elementos = XDocument
            .Load(Path.Combine(Raiz, "Views", "VentanaSeparadorCsv.xaml"))
            .Descendants()
            .ToList();

        foreach (string opcion in new[] { "PuntoYComa", "Coma", "Tabulador" })
        {
            XElement radio = elementos.Single(e =>
                e.Name.LocalName == "RadioButton"
                && (string?)e.Attribute(x + "Name") == opcion);
            Assert.NotNull(radio.Attribute("Content"));
        }

        Assert.Contains(elementos, e =>
            e.Name.LocalName == "Button"
            && (string?)e.Attribute("IsDefault") == "True"
            && ((string?)e.Attribute("Content"))?.Contains("Boton.Aceptar") == true);
        Assert.Contains(elementos, e =>
            e.Name.LocalName == "Button"
            && (string?)e.Attribute("IsCancel") == "True"
            && ((string?)e.Attribute("Content"))?.Contains("Boton.Cancelar") == true);
    }

    [Fact]
    public void LasFechasSeCreanConElReloj()
    {
        // Regla textual: no distingue comentarios ni cadenas y no ve constructores partidos en
        // varias líneas. Basta para que todo «hoy» siga saliendo de Reloj salvo el registro.
        string[] exentos = ["Reloj.cs", "RegistroErrores.cs"];
        string[] relojes = ["DateTime.Today", "DateTime.Now", "DateTime.UtcNow"];

        Assert.Contains(FicherosDeCodigo(), f => Path.GetFileName(f) == "Reloj.cs");

        foreach (string fichero in FicherosDeCodigo().Where(f => !exentos.Contains(Path.GetFileName(f))))
        {
            string texto = File.ReadAllText(fichero);
            foreach (string reloj in relojes)
            {
                Assert.False(
                    texto.Contains(reloj, StringComparison.Ordinal),
                    $"{Path.GetFileName(fichero)} usa {reloj}: el día sale de Reloj.");
            }

            foreach (string linea in texto.Split('\n').Where(l => l.Contains("new DateTime(", StringComparison.Ordinal)))
            {
                Assert.Contains("DateTimeKind", linea);
            }
        }
    }

    [Fact]
    public void LosFicherosDeCodigoIncluyenTodasLasCapas()
    {
        // Canario: si una mudanza deja una carpeta fuera, las reglas de fuentes pasarían vacías.
        Assert.Contains(FicherosDeCodigo(), f => Path.GetFileName(f) == "MainViewModel.cs");
        Assert.Contains(FicherosDeCodigo(), f => Path.GetFileName(f) == "Solicitud.cs");
        Assert.Contains(FicherosDeCodigo(), f => Path.GetFileName(f) == "AppDbContext.cs");
        Assert.Contains(FicherosDeCodigo(), f => Path.GetFileName(f) == "RegistroErrores.cs");
        Assert.Contains(FicherosDeCodigo(), f => Path.GetFileName(f) == "LectorAdjuntos.cs");
    }

    [Fact]
    public void LosFicherosDelModeloDeVistaSalenDelNamespace()
    {
        Assert.Contains(FicherosDelModeloDeVista(), f => Path.GetFileName(f) == "MainViewModel.cs");
        Assert.Contains(FicherosDelModeloDeVista(), f => Path.GetFileName(f) == "SolicitudEdicionViewModel.cs");
    }

    [Fact]
    public void LosFicherosDeTestIncluyenLasReglasDeArquitecturaYFuentes()
    {
        Assert.Contains(FicherosDeTest(), f => Path.GetFileName(f) == "ArquitecturaTests.cs");
        Assert.Contains(FicherosDeTest(), f => Path.GetFileName(f) == "FuentesTests.cs");
    }

    private static List<string> ClavesUsadas()
    {
        List<string> deCodigo = FicherosDeCodigo()
            .SelectMany(f => Claves(File.ReadAllText(f), ClaveEnCodigo()))
            .ToList();

        List<string> deXaml = FicherosDeXaml()
            .SelectMany(f =>
            {
                string texto = File.ReadAllText(f);
                return Claves(texto, ClaveEnXaml()).Concat(Claves(texto, ClaveDeParametro()));
            })
            .ToList();

        return deCodigo
            .Concat(deXaml)
            // "Columna." + nombre se resuelve en ColumnaItem; lo cubre el test de columnas.
            .Where(clave => !clave.EndsWith('.'))
            .Distinct()
            .Order()
            .ToList();
    }

    private static IEnumerable<string> Claves(string texto, Regex patron) =>
        patron.Matches(texto).Select(m => m.Groups[1].Value);

    private static List<XElement> Columnas() =>
        XDocument.Load(Path.Combine(Raiz, "Views", "MainWindow.xaml"))
            .Descendants()
            .Where(e => e.Name.LocalName is "DataGridTextColumn" or "DataGridTemplateColumn")
            .ToList();

    private static List<string> NombresDeColumna()
    {
        XNamespace x = "http://schemas.microsoft.com/winfx/2006/xaml";
        return Columnas()
            .Select(c => (string?)c.Attribute(x + "Name"))
            .Where(nombre => nombre is not null)
            .Select(nombre => nombre!)
            .ToList();
    }

    private static IEnumerable<string> FicherosDeCodigo() =>
        CarpetasDeCapa
            .Select(carpeta => Path.Combine(Raiz, carpeta))
            .Prepend(Raiz)
            .Where(Directory.Exists)
            .SelectMany(carpeta => Directory.EnumerateFiles(carpeta, "*.cs", SearchOption.TopDirectoryOnly));

    private static IEnumerable<string> FicherosDelModeloDeVista() =>
        FicherosDeCodigo()
            .Where(f => File.ReadAllText(f).Contains("namespace GestorSolicitudes.ViewModels"));

    private static IEnumerable<string> FicherosDeXaml() =>
        Directory.EnumerateFiles(Raiz, "*.xaml", SearchOption.TopDirectoryOnly)
            .Concat(Directory.EnumerateFiles(Path.Combine(Raiz, "Views"), "*.xaml"));

    private static IEnumerable<string> FicherosDeTest()
    {
        string carpeta = Path.Combine(Raiz, "GestorSolicitudes.Tests");

        return Directory
            .EnumerateFiles(carpeta, "*.cs", SearchOption.AllDirectories)
            .Where(f => !Path.GetRelativePath(carpeta, f).Split(Path.DirectorySeparatorChar).Any(s => s is "bin" or "obj"));
    }

    private static string RaizDelProyecto()
    {
        var carpeta = new DirectoryInfo(AppContext.BaseDirectory);

        while (carpeta is not null && !File.Exists(Path.Combine(carpeta.FullName, "GestorSolicitudes.slnx")))
        {
            carpeta = carpeta.Parent;
        }

        Assert.NotNull(carpeta);
        return carpeta!.FullName;
    }

    [GeneratedRegex(@"(?:Localizacion|Traducciones)\.Texto\(""([^""]+)""")]
    private static partial Regex ClaveEnCodigo();

    [GeneratedRegex(@"\{DynamicResource\s+([^\s}]+)\}")]
    private static partial Regex ClaveEnXaml();

    [GeneratedRegex(@"ConverterParameter=([A-Za-z0-9_.]+)")]
    private static partial Regex ClaveDeParametro();
}
