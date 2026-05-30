// =============================================================================
// Creacionales/AbstractFactory.cs
// =============================================================================
// Patrón Abstract Factory — garantiza que formato + strategy + handler
// sean siempre compatibles entre sí para cada perfil de usuario.
//
// DIP: el pipeline (Facade) depende de IPerfilFactory, nunca de clases concretas.
// OCP: agregar "PerfilComplianceFactory" no toca ninguna fábrica existente.
// LSP: cualquier IPerfilFactory concreta puede reemplazar a otra en el pipeline.
// =============================================================================

namespace FinanTech.Creacionales;

using FinanTech.Interfaces;
using FinanTech.Comportamiento;

/// <summary>
/// Fábrica abstracta: contrato para crear la familia completa
/// de objetos asociados a un perfil de usuario.
/// </summary>
public interface IPerfilFactory
{
    string            NombrePerfil      { get; }
    IReporteStrategy  CrearStrategy();
    IReporteFactory   CrearReporteFactory();
    IEntregaHandler   CrearHandler();
}

// ─────────────────────────────────────────────────────────────────────────────
// Familias concretas — cada una garantiza compatibilidad interna
// ─────────────────────────────────────────────────────────────────────────────

/// <summary>
/// Familia Ejecutivo:
///   PDF (apropiado para presentaciones) + Estrategia resumida + Correo.
/// </summary>
public class PerfilEjecutivoFactory : IPerfilFactory
{
    public string NombrePerfil => "Ejecutivo";

    public IReporteStrategy CrearStrategy()        => new EjecutivoStrategy();
    public IReporteFactory  CrearReporteFactory()  => new PdfReporteFactory();
    public IEntregaHandler  CrearHandler()         => new CorreoHandler("ejecutivos@finantech.com");
}

/// <summary>
/// Familia Auditor:
///   Excel (facilita filtros manuales) + Detalle completo + Carpeta compartida.
/// </summary>
public class PerfilAuditorFactory : IPerfilFactory
{
    public string NombrePerfil => "Auditor";

    public IReporteStrategy        CrearStrategy()        => new AuditorStrategy();
    public IReporteFactory         CrearReporteFactory()  => new ExcelReporteFactory();
    public virtual IEntregaHandler CrearHandler()         => new CarpetaHandler("/reportes/auditoria/");
}

/// <summary>
/// Familia Analista:
///   CSV (compatible con R/Python) + Series de tiempo + API de BI.
/// </summary>
public class PerfilAnalistaFactory : IPerfilFactory
{
    public string NombrePerfil => "Analista";

    public IReporteStrategy CrearStrategy()        => new AnalistaStrategy();
    public IReporteFactory  CrearReporteFactory()  => new CsvReporteFactory(",");
    public IEntregaHandler  CrearHandler()         => new ApiHandler("https://bi.finantech.com/api/reportes");
}

/// <summary>
/// Familia Gerente Regional — OCP en acción: clase nueva sin tocar las anteriores.
/// Usa cadena de entrega: correo → carpeta (fallback).
/// </summary>
public class PerfilGerenteFactory : IPerfilFactory
{
    public string NombrePerfil => "Gerente";

    public IReporteStrategy CrearStrategy()       => new GerenteRegionalStrategy();
    public IReporteFactory  CrearReporteFactory() => new PdfReporteFactory();

    public IEntregaHandler CrearHandler()
    {
        // Chain of Responsibility configurada dentro de la fábrica
        var correo  = new CorreoHandler("gerencia@finantech.com");
        var carpeta = new CarpetaHandler("/reportes/gerencia/");
        correo.SetSiguiente(carpeta);
        return correo;
    }
}

// ─────────────────────────────────────────────────────────────────────────────
// Registro de fábricas — punto único de configuración
// ─────────────────────────────────────────────────────────────────────────────

/// <summary>
/// Registro central de perfiles. Punto de acceso único al catálogo de fábricas.
/// Agregar un perfil nuevo = agregar una línea al diccionario.
/// </summary>
public static class RegistroPerfiles
{
    private static readonly Dictionary<string, IPerfilFactory> _registro =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["Ejecutivo"] = new PerfilEjecutivoFactory(),
            ["Auditor"]   = new PerfilAuditorFactory(),
            ["Analista"]  = new PerfilAnalistaFactory(),
            ["Gerente"]   = new PerfilGerenteFactory(),
        };

    /// <summary>
    /// Registra una nueva fábrica de perfil en tiempo de ejecución.
    /// Permite extender el sistema sin recompilar (OCP al máximo).
    /// </summary>
    public static void Registrar(string nombrePerfil, IPerfilFactory fabrica)
        => _registro[nombrePerfil] = fabrica;

    public static IPerfilFactory ObtenerFabrica(string tipoUsuario)
    {
        if (_registro.TryGetValue(tipoUsuario, out var fabrica))
            return fabrica;

        throw new ArgumentException(
            $"Perfil '{tipoUsuario}' no registrado. " +
            $"Disponibles: {string.Join(", ", _registro.Keys)}"
        );
    }
}
