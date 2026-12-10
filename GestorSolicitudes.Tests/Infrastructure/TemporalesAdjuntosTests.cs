namespace GestorSolicitudes.Tests;

using System.IO;
using GestorSolicitudes.Infrastructure;

public class TemporalesAdjuntosTests
{
    private const string NombreCv = "cv.pdf";

    [Fact]
    public void Escribir_GuardaElContenidoConSuNombreEnUnaCarpetaPropia()
    {
        string carpeta = TestDb.NuevaCarpeta();

        string ruta = TemporalesAdjuntos.Escribir("cv-final.pdf", [1, 2, 3], carpeta);

        Assert.StartsWith(carpeta, ruta);
        Assert.Equal("cv-final.pdf", Path.GetFileName(ruta));
        Assert.Equal([1, 2, 3], File.ReadAllBytes(ruta));
    }

    [Fact]
    public void Escribir_DosVeces_NoComparteCarpeta()
    {
        string carpeta = TestDb.NuevaCarpeta();

        string primera = TemporalesAdjuntos.Escribir(NombreCv, [1], carpeta);
        string segunda = TemporalesAdjuntos.Escribir(NombreCv, [2], carpeta);

        Assert.NotEqual(Path.GetDirectoryName(primera), Path.GetDirectoryName(segunda));
        Assert.True(File.Exists(primera));
        Assert.True(File.Exists(segunda));
    }

    [Fact]
    public void Escribir_DescartaLaRutaDelNombre()
    {
        string carpeta = TestDb.NuevaCarpeta();

        string ruta = TemporalesAdjuntos.Escribir(@"..\..\fuera.pdf", [1], carpeta);

        Assert.Equal("fuera.pdf", Path.GetFileName(ruta));
        Assert.StartsWith(carpeta, ruta);
    }

    [Fact]
    public void Escribir_SustituyeCaracteresInvalidos()
    {
        string ruta = TemporalesAdjuntos.Escribir("cv:malo.pdf", [1], TestDb.NuevaCarpeta());

        Assert.Equal("cv_malo.pdf", Path.GetFileName(ruta));
    }

    [Theory]
    [InlineData("")]
    [InlineData("..")]
    public void Escribir_SinNombreUsable_UsaDocumento(string nombre)
    {
        string ruta = TemporalesAdjuntos.Escribir(nombre, [1], TestDb.NuevaCarpeta());

        Assert.Equal("documento", Path.GetFileName(ruta));
    }

    [Fact]
    public void Limpiar_BorraLaCarpetaConSuContenido()
    {
        string carpeta = TestDb.NuevaCarpeta();
        TemporalesAdjuntos.Escribir(NombreCv, [1], carpeta);

        TemporalesAdjuntos.Limpiar(carpeta);

        Assert.False(Directory.Exists(carpeta));
    }

    [Fact]
    public void Limpiar_SinCarpeta_NoLanza()
    {
        string carpeta = Path.Combine(TestDb.NuevaCarpeta(), "no-existe");

        TemporalesAdjuntos.Limpiar(carpeta);

        Assert.False(Directory.Exists(carpeta));
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void LimpiarSiEsPrimera_SoloLaPrimeraBorraLosTemporales(bool esPrimera, bool sobrevive)
    {
        string carpeta = TestDb.NuevaCarpeta();
        TemporalesAdjuntos.Escribir(NombreCv, [1], carpeta);

        TemporalesAdjuntos.LimpiarSiEsPrimera(esPrimera, carpeta);

        Assert.Equal(sobrevive, Directory.Exists(carpeta));
    }

    [Fact]
    public void LimpiarSiEsPrimera_ConDosInstancias_LaSegundaConservaLoDeLaPrimera()
    {
        string carpeta = TestDb.NuevaCarpeta();
        string nombre = "GestorSolicitudes.Tests." + Guid.NewGuid().ToString("N");
        using var primera = new InstanciaUnica(nombre);
        using var segunda = new InstanciaUnica(nombre);
        string ruta = TemporalesAdjuntos.Escribir(NombreCv, [1], carpeta);

        TemporalesAdjuntos.LimpiarSiEsPrimera(segunda.EsPrimera, carpeta);
        Assert.True(File.Exists(ruta));

        TemporalesAdjuntos.LimpiarSiEsPrimera(primera.EsPrimera, carpeta);
        Assert.False(Directory.Exists(carpeta));
    }

    [Fact]
    public void LimpiarDocumento_BorraSoloLaCarpetaDelDocumento()
    {
        string raiz = TestDb.NuevaCarpeta();
        string ruta = TemporalesAdjuntos.Escribir(NombreCv, [1], raiz);
        string otra = TemporalesAdjuntos.Escribir(NombreCv, [2], raiz);

        TemporalesAdjuntos.LimpiarDocumento(ruta, raiz);

        Assert.False(Directory.Exists(Path.GetDirectoryName(ruta)));
        Assert.True(Directory.Exists(Path.GetDirectoryName(otra)));
    }

    [Fact]
    public void LimpiarDocumento_RutaFueraDeLosTemporales_NoBorraNada()
    {
        string raiz = TestDb.NuevaCarpeta();
        string ajena = TestDb.NuevaCarpeta();
        string fichero = Path.Combine(ajena, NombreCv);
        File.WriteAllBytes(fichero, [1]);

        TemporalesAdjuntos.LimpiarDocumento(fichero, raiz);

        Assert.True(File.Exists(fichero));
    }

    [Fact]
    public void LimpiarDocumento_FicheroSueltoEnLaRaiz_NoBorraLaRaiz()
    {
        string raiz = TestDb.NuevaCarpeta();
        string fichero = Path.Combine(raiz, NombreCv);
        File.WriteAllBytes(fichero, [1]);

        TemporalesAdjuntos.LimpiarDocumento(fichero, raiz);

        Assert.True(File.Exists(fichero));
    }
}
