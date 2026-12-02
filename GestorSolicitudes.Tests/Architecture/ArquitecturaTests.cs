namespace GestorSolicitudes.Tests;

using System.Text.RegularExpressions;
using ArchUnitNET.Domain;
using ArchUnitNET.Fluent;
using ArchUnitNET.Loader;
using GestorSolicitudes.Data;
using GestorSolicitudes.ViewModels;
using static ArchUnitNET.Fluent.ArchRuleDefinition;

/// <summary>
/// Reglas de arquitectura: las capas solo pueden depender "hacia abajo". El corazón de la
/// regla es el típico MainViewModel: los ViewModels hablan con Models/Data/Helpers, pero
/// jamás con las Vistas ni para lo contrario. Cualquiera que toque esto sin avisar se entera
/// corriendo los tests.
/// </summary>
public class ArquitecturaTests
{
    private const string AppNamespace = @"^GestorSolicitudes\.";

    private static readonly Architecture Arquitectura =
        new ArchLoader().LoadAssemblies(typeof(MainViewModel).Assembly).Build();

    private static readonly IReadOnlyCollection<IType> CapaModelos = EnNamespace("Models");
    private static readonly IReadOnlyCollection<IType> CapaDatos = EnNamespace("Data");
    private static readonly IReadOnlyCollection<IType> CapaHelpers = EnNamespace("Helpers");

    private static readonly IReadOnlyCollection<IType> CapaInfraestructura = EnNamespace("Infrastructure");
    private static readonly IReadOnlyCollection<IType> CapaConversores = EnNamespace("Converters");
    private static readonly IReadOnlyCollection<IType> CapaVistaModelos = EnNamespace("ViewModels");
    private static readonly IReadOnlyCollection<IType> CapaVistas = EnNamespace("Views");

    // Lo que vive en el raíz (App, Localizacion, Idioma...): el "arranque" que sí puede
    // referenciar las demás capas (crea la ventana, inyecta diccionarios de recursos).
    private static readonly IReadOnlyCollection<IType> Nucleo =
        Arquitectura.Types.Where(t => Regex.IsMatch(t.FullName, @"^GestorSolicitudes\.[^.]+$")).ToArray();

    private static IReadOnlyCollection<IType> EnNamespace(string capa) =>
        Arquitectura.Types
            .Where(t => Regex.IsMatch(t.FullName, $@"^{AppNamespace}{capa}\.[^.]+$"))
            .ToArray();

    private static void Verificar(ICanBeEvaluated regla)
    {
        IReadOnlyCollection<string>? fallos = regla.Evaluate(Arquitectura)
            .Where(resultado => !resultado.Passed)
            .Select(resultado => resultado.ToString())
            .ToArray();
        Assert.True(fallos.Count == 0, string.Join(Environment.NewLine, fallos));
    }

    [Fact]
    public void LosModelosNoDependenDeNingunaOtraCapa() =>
        Verificar(
            Types().That().Are(CapaModelos)
                .Should().NotDependOnAny(CapaDatos)
                .AndShould().NotDependOnAny(CapaHelpers)
                .AndShould().NotDependOnAny(CapaInfraestructura)
                .AndShould().NotDependOnAny(CapaConversores)
                .AndShould().NotDependOnAny(CapaVistaModelos)
                .AndShould().NotDependOnAny(CapaVistas));

    [Fact]
    public void LosDatosSoloDependenDeLosModelos() =>
        Verificar(
            Types().That().Are(CapaDatos)
                .Should().NotDependOnAny(CapaHelpers)
                .AndShould().NotDependOnAny(CapaInfraestructura)
                .AndShould().NotDependOnAny(CapaConversores)
                .AndShould().NotDependOnAny(CapaVistaModelos)
                .AndShould().NotDependOnAny(CapaVistas));

    [Fact]
    public void LosHelpersNoDependenDeDatosNiVistas() =>
        Verificar(
            Types().That().Are(CapaHelpers)
                .Should().NotDependOnAny(CapaDatos)
                .AndShould().NotDependOnAny(CapaInfraestructura)
                .AndShould().NotDependOnAny(CapaConversores)
                .AndShould().NotDependOnAny(CapaVistaModelos)
                .AndShould().NotDependOnAny(CapaVistas));

    [Fact]
    public void LaInfraestructuraNoDependeDeDatosNiDeLasCapasSuperiores() =>
        Verificar(
            Types().That().Are(CapaInfraestructura)
                .Should().NotDependOnAny(CapaDatos)
                .AndShould().NotDependOnAny(CapaConversores)
                .AndShould().NotDependOnAny(CapaVistaModelos)
                .AndShould().NotDependOnAny(CapaVistas));

    [Fact]
    public void LaInfraestructuraContieneSusTipos()
    {
        // Canario: si una mudanza deja la capa vacía, las reglas de arriba pasarían sin
        // comparar nada y ArchUnitNET no avisaría.
        string[] esperados =
        [
            "RegistroErrores",
            "InstanciaUnica",
            "PreferenciaCsv",
            "PreferenciaIdioma",
            "AdjuntosHelper",
            "DocumentoDemasiadoGrandeException",
            "DocumentoHelper",
            "LectorAdjuntos",
            "TemporalesAdjuntos",
            "Reloj",
        ];

        Assert.All(esperados, tipo => Assert.Contains(tipo, CapaInfraestructura.Select(t => t.Name)));
    }

    [Fact]
    public void LosConversoresNoDependenDeDatosNiDeLasVistas() =>
        Verificar(
            Types().That().Are(CapaConversores)
                .Should().NotDependOnAny(CapaDatos)
                .AndShould().NotDependOnAny(CapaVistaModelos)
                .AndShould().NotDependOnAny(CapaVistas));

    [Fact]
    public void LosVistaModelosNoDependenDeVistasNiConversores() =>
        Verificar(
            Types().That().Are(CapaVistaModelos)
                .Should().NotDependOnAny(CapaVistas)
                .AndShould().NotDependOnAny(CapaConversores));

    [Fact]
    public void NingunaOtraCapaQueNoSeaElNucleoDependeDeLasVistas() =>
        Verificar(
            Types().That().AreNot(CapaVistas).And().AreNot(Nucleo)
                .Should().NotDependOnAny(CapaVistas));

    [Fact]
    public void LasEntidadesNoExponenSettersPublicos()
    {
        using var db = new AppDbContext(TestDb.NuevaRuta());
        string[] infractoras = db.Model.GetEntityTypes()
            .SelectMany(tipo => tipo.ClrType.GetProperties())
            .Where(propiedad => propiedad.SetMethod?.IsPublic == true)
            .Select(propiedad => $"{propiedad.DeclaringType!.Name}.{propiedad.Name}")
            .ToArray();

        Assert.True(infractoras.Length == 0, string.Join(Environment.NewLine, infractoras));
    }
}
