// =============================================================================
// Interfaces/Contratos.cs
// =============================================================================
// Principio de Segregación de Interfaces (ISP):
//   cada interfaz define UN contrato mínimo y cohesivo.
//   Ninguna clase concreta está obligada a implementar métodos que no usa.
//
// Principio de Inversión de Dependencias (DIP):
//   todos los módulos de alto nivel dependen de estas abstracciones,
//   nunca de implementaciones concretas.
// =============================================================================

namespace FinanTech.Interfaces;

// ─────────────────────────────────────────────────────────────────────────────
// Modelos de datos
// ─────────────────────────────────────────────────────────────────────────────

/// <summary>Datos financieros agregados de entrada al sistema.</summary>
public record DatosFinancieros(
    string Periodo,
    string Sucursal,
    List<Dictionary<string, object>> Kpis,
    List<Dictionary<string, object>> Transacciones,
    List<Dictionary<string, object>> Series,
    Dictionary<string, object>?      Metadata = null
)
{
    public Dictionary<string, object> Metadata { get; init; } = Metadata ?? new();
}

/// <summary>
/// Resultado del pipeline. Inmutable una vez construido.
/// SRP: solo transporta datos — no sabe cómo fue creado ni cómo será entregado.
/// </summary>
public record Reporte(
    string                     Titulo,
    Dictionary<string, object> Contenido,
    string                     Formato,
    string                     TipoUsuario,
    string                     Sucursal = "Central"
)
{
    public override string ToString() => $"[{Formato}] {Titulo} ({TipoUsuario})";
}

// ─────────────────────────────────────────────────────────────────────────────
// ISP: una interfaz por responsabilidad
// ─────────────────────────────────────────────────────────────────────────────

/// <summary>
/// Contrato para el patrón Strategy.
/// Cada implementación encapsula el algoritmo de procesamiento
/// de un tipo de usuario específico.
/// </summary>
public interface IReporteStrategy
{
    Dictionary<string, object> Procesar(DatosFinancieros datos);
}

/// <summary>
/// Contrato para el patrón Factory Method.
/// Cada implementación sabe cómo construir un formato de archivo.
/// </summary>
public interface IReporteFactory
{
    Reporte CrearReporte(Dictionary<string, object> contenido,
                         string tipoUsuario,
                         string sucursal);
}

/// <summary>
/// Contrato para el patrón Decorator.
/// Cada decorador aplica una transformación al contenido
/// sin alterar la interfaz visible desde afuera.
/// </summary>
public interface ITransformador
{
    Dictionary<string, object> Transformar(Dictionary<string, object> contenido);
}

/// <summary>
/// Contrato para el patrón Chain of Responsibility.
/// Cada handler sabe entregar por un canal específico
/// y puede delegar al siguiente en la cadena.
/// </summary>
public interface IEntregaHandler
{
    bool Manejar(Reporte reporte);
    IEntregaHandler SetSiguiente(IEntregaHandler handler);
}

/// <summary>
/// Contrato para el patrón Adapter.
/// Abstrae la API específica de cada librería de generación de archivos.
/// </summary>
public interface IGeneradorArchivo
{
    string Generar(Dictionary<string, object> contenido, string ruta);
}

/// <summary>
/// Contrato para el patrón Observer — los suscriptores reciben eventos.
/// </summary>
public interface IObserver
{
    void Actualizar(string evento, Reporte reporte, string detalle = "");
}

/// <summary>Complemento del Observer: el sujeto que emite eventos.</summary>
public interface IObservable
{
    void Suscribir(IObserver observer);
    void Desuscribir(IObserver observer);
    void Notificar(string evento, Reporte reporte, string detalle = "");
}

/// <summary>
/// Contrato para el patrón Composite.
/// Permite tratar reportes simples y consolidados de forma uniforme.
/// </summary>
public interface IComponenteReporte
{
    Dictionary<string, object> ObtenerContenido();
    string                     ObtenerTitulo();
    int                        ObtenerTamanio();
}
