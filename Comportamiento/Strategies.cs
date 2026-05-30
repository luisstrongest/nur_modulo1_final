// =============================================================================
// Comportamiento/Strategies.cs
// =============================================================================
// Patrón Strategy — OCP + SRP aplicados al procesamiento por tipo de usuario.
//
// OCP: agregar un nuevo tipo de usuario = crear una clase nueva aquí.
//      No se toca ninguna clase existente.
//
// SRP: cada strategy solo sabe cómo procesar para su tipo de usuario.
//      No sabe nada de formatos, transformaciones ni entrega.
// =============================================================================

namespace FinanTech.Comportamiento;

using FinanTech.Interfaces;

/// <summary>
/// Procesa datos para perfil Ejecutivo.
/// Prioriza KPIs de alto nivel y tendencia general.
/// </summary>
public class EjecutivoStrategy : IReporteStrategy
{
    public Dictionary<string, object> Procesar(DatosFinancieros datos)
    {
        return new Dictionary<string, object>
        {
            ["titulo"]    = $"Resumen Ejecutivo — {datos.Periodo}",
            ["kpis"]      = datos.Kpis.Take(3).ToList(),
            ["tendencia"] = datos.Metadata.GetValueOrDefault("tendencia", "Estable"),
            ["sucursal"]  = datos.Sucursal,
            ["nivel"]     = "ejecutivo",
        };
    }
}

/// <summary>
/// Procesa datos para perfil Auditor.
/// Requiere el registro completo de transacciones y firma digital.
/// </summary>
public class AuditorStrategy : IReporteStrategy
{
    public Dictionary<string, object> Procesar(DatosFinancieros datos)
    {
        return new Dictionary<string, object>
        {
            ["titulo"]           = $"Reporte de Auditoría — {datos.Periodo}",
            ["transacciones"]    = datos.Transacciones,
            ["kpis"]             = datos.Kpis,
            ["firma_requerida"]  = true,
            ["timestamp"]        = datos.Metadata.GetValueOrDefault("timestamp", ""),
            ["sucursal"]         = datos.Sucursal,
            ["nivel"]            = "auditoria",
        };
    }
}

/// <summary>
/// Procesa datos para perfil Analista.
/// Incluye series de tiempo, outliers y configuración de gráficas.
/// </summary>
public class AnalistaStrategy : IReporteStrategy
{
    public Dictionary<string, object> Procesar(DatosFinancieros datos)
    {
        return new Dictionary<string, object>
        {
            ["titulo"]    = $"Análisis Técnico — {datos.Periodo}",
            ["series"]    = datos.Series,
            ["kpis"]      = datos.Kpis,
            ["graficas"]  = true,
            ["outliers"]  = datos.Metadata.GetValueOrDefault("outliers", new List<object>()),
            ["sucursal"]  = datos.Sucursal,
            ["nivel"]     = "analisis",
        };
    }
}

/// <summary>
/// Procesa datos para perfil Gerente Regional.
/// OCP en acción: clase nueva sin tocar las anteriores.
/// </summary>
public class GerenteRegionalStrategy : IReporteStrategy
{
    public Dictionary<string, object> Procesar(DatosFinancieros datos)
    {
        return new Dictionary<string, object>
        {
            ["titulo"]     = $"Reporte Gerencial Regional — {datos.Periodo}",
            ["kpis"]       = datos.Kpis,
            ["sucursales"] = datos.Metadata.GetValueOrDefault("sucursales_cargo", new List<string>()),
            ["resumen"]    = datos.Metadata.GetValueOrDefault("resumen_regional", new Dictionary<string, object>()),
            ["sucursal"]   = datos.Sucursal,
            ["nivel"]      = "gerencial",
        };
    }
}
