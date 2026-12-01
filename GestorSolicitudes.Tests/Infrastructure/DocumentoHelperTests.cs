namespace GestorSolicitudes.Tests;

using System.IO;
using System.IO.Compression;
using GestorSolicitudes.Infrastructure;

public class DocumentoHelperTests
{
    [Fact]
    public void ExtraerTextoDocx_DevuelveElTextoDeLosParrafos()
    {
        string xml = "<w:document><w:body><w:p><w:r><w:t>Hola mundo</w:t></w:r></w:p>"
            + "<w:p><w:r><w:t>Segunda linea &amp; Cia</w:t></w:r></w:p></w:body></w:document>";
        string ruta = EscribirZip("documento.docx", "word/document.xml", xml);

        string texto = DocumentoHelper.ExtraerTextoDocx(ruta);

        Assert.Contains("Hola mundo", texto);
        Assert.Contains("Segunda linea & Cia", texto);
        Assert.DoesNotContain("<", texto);
    }

    [Fact]
    public void ExtraerTextoOdt_DevuelveElTextoDeLosParrafos()
    {
        string xml = "<office:document-content><office:body><office:text>"
            + "<text:p>Hola desde LibreOffice</text:p><text:p>Segundo parrafo</text:p>"
            + "</office:text></office:body></office:document-content>";
        string ruta = EscribirZip("documento.odt", "content.xml", xml);

        string texto = DocumentoHelper.ExtraerTextoOdt(ruta);

        Assert.Contains("Hola desde LibreOffice", texto);
        Assert.Contains("Segundo parrafo", texto);
        Assert.DoesNotContain("<", texto);
    }

    [Fact]
    public void ExtraerTextoDocx_SinElXmlEsperadoDevuelveVacio()
    {
        string ruta = EscribirZip("raro.docx", "otra.xml", "<a/>");

        Assert.Equal(string.Empty, DocumentoHelper.ExtraerTextoDocx(ruta));
    }

    [Fact]
    public void ExtraerTextoDocx_CuandoElTextoSuperaElLimiteLanza()
    {
        string xml = "<w:p>" + new string('a', DocumentoHelper.LimiteTexto) + "</w:p>";
        string ruta = EscribirZip("enorme.docx", "word/document.xml", xml);

        Assert.Throws<DocumentoDemasiadoGrandeException>(() => DocumentoHelper.ExtraerTextoDocx(ruta));
    }

    private static string EscribirZip(string nombre, string entrada, string contenido)
    {
        string ruta = Path.Combine(TestDb.NuevaCarpeta(), nombre);
        using FileStream archivo = File.Create(ruta);
        using var zip = new ZipArchive(archivo, ZipArchiveMode.Create);
        using StreamWriter escritor = new(zip.CreateEntry(entrada).Open());
        escritor.Write(contenido);
        return ruta;
    }
}
