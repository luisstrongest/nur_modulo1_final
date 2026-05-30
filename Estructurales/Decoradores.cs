// =============================================================================
// Estructurales/Decoradores.cs
// =============================================================================
// Patrón Decorator  — transformaciones opcionales y combinables.
// Patrón Adapter    — abstracción de librerías externas de generación.
// Patrón Composite  — reportes simples y consolidados bajo la misma interfaz.
//
// Decorator resuelve la explosión combinatoria del constructor inflado:
//   en lugar de 2^n combinaciones booleanas,
//   cada transformación es una capa independiente apilable en cualquier orden.
//
// SRP: cada decorador aplica UNA sola transformación.
// OCP: agregar "DecoradorNumeracionPaginas" = nueva clase, nada más.
// LSP: cualquier ITransformador puede sustituir a otro sin romper el pipeline.
// =============================================================================

namespace FinanTech.Estructurales;

using System.Text;
using System.IO.Compression;
using FinanTech.Interfaces;

// ─────────────────────────────────────────────────────────────────────────────
// Decorator — transformaciones apilables
// ─────────────────────────────────────────────────────────────────────────────

/// <summary>
/// Transformador nulo — devuelve el contenido sin modificar.
/// Punto de inicio de la cadena de decoradores.
/// </summary>
public class TransformadorIdentidad : ITransformador
{
    public Dictionary<string, object> Transformar(Dictionary<string, object> contenido)
        => contenido;
}

/// <summary>
/// Decorator base — envuelve otro ITransformador y delega la llamada,
/// permitiendo apilar transformaciones en cualquier orden.
/// </summary>
public abstract class TransformadorBase : ITransformador
{
    private readonly ITransformador? _envuelto;

    protected TransformadorBase(ITransformador? envuelto = null)
        => _envuelto = envuelto;

    public virtual Dictionary<string, object> Transformar(Dictionary<string, object> contenido)
    {
        if (_envuelto is not null)
            return _envuelto.Transformar(contenido);
        return contenido;
    }
}

/// <summary>Agrega encabezado corporativo al contenido del reporte.</summary>
public class DecoradorEncabezado : TransformadorBase
{
    private readonly string _empresa;

    public DecoradorEncabezado(ITransformador? envuelto = null,
                               string empresa = "FinanTech Solutions S.A.")
        : base(envuelto) => _empresa = empresa;

    public override Dictionary<string, object> Transformar(Dictionary<string, object> contenido)
    {
        var resultado = new Dictionary<string, object>(base.Transformar(contenido))
        {
            ["_encabezado"] = new Dictionary<string, string>
            {
                ["empresa"]        = _empresa,
                ["version"]        = "2.0",
                ["clasificacion"]  = "INTERNO",
            }
        };
        Console.WriteLine("    [Decorador] Encabezado corporativo agregado");
        return resultado;
    }
}

/// <summary>Agrega marca de agua de confidencialidad al reporte.</summary>
public class DecoradorMarcaDeAgua : TransformadorBase
{
    private readonly string _marca;

    public DecoradorMarcaDeAgua(ITransformador? envuelto = null,
                                string marca = "CONFIDENCIAL")
        : base(envuelto) => _marca = marca;

    public override Dictionary<string, object> Transformar(Dictionary<string, object> contenido)
    {
        var resultado = new Dictionary<string, object>(base.Transformar(contenido))
        {
            ["_marca_agua"] = _marca
        };
        Console.WriteLine($"    [Decorador] Marca de agua '{_marca}' aplicada");
        return resultado;
    }
}

/// <summary>
/// Cifra el contenido sensible del reporte.
/// Simula AES-256 con Base64 para no requerir dependencias externas.
/// En producción usaría System.Security.Cryptography.Aes.
/// </summary>
public class DecoradorCifrado : TransformadorBase
{
    private readonly string _nivel;

    public DecoradorCifrado(ITransformador? envuelto = null,
                            string nivel = "AES-256")
        : base(envuelto) => _nivel = nivel;

    public override Dictionary<string, object> Transformar(Dictionary<string, object> contenido)
    {
        var resultado = new Dictionary<string, object>(base.Transformar(contenido))
        {
            ["_cifrado"]    = true,
            ["_algoritmo"]  = _nivel,
        };

        // Simulación de cifrado en campos sensibles
        if (resultado.TryGetValue("transacciones", out var txns))
        {
            var raw = Encoding.UTF8.GetBytes(txns.ToString() ?? "");
            resultado["transacciones"] = Convert.ToBase64String(raw);
        }

        Console.WriteLine($"    [Decorador] Cifrado {_nivel} aplicado");
        return resultado;
    }
}

/// <summary>Comprime el contenido para reducir tamaño en transferencia.</summary>
public class DecoradorCompresion : TransformadorBase
{
    public DecoradorCompresion(ITransformador? envuelto = null)
        : base(envuelto) { }

    public override Dictionary<string, object> Transformar(Dictionary<string, object> contenido)
    {
        var resultado = new Dictionary<string, object>(base.Transformar(contenido))
        {
            ["_comprimido"] = true,
        };

        if (resultado.TryGetValue("series", out var series))
        {
            var raw = Encoding.UTF8.GetBytes(series.ToString() ?? "");
            using var output = new MemoryStream();
            using (var gzip = new GZipStream(output, CompressionMode.Compress))
                gzip.Write(raw, 0, raw.Length);

            resultado["series_compressed"] = Convert.ToBase64String(output.ToArray());
            resultado.Remove("series");
        }

        Console.WriteLine("    [Decorador] Compresión GZip aplicada");
        return resultado;
    }
}

// ─────────────────────────────────────────────────────────────────────────────
// Adapter — aísla librerías externas de generación de archivos
// ─────────────────────────────────────────────────────────────────────────────

/// <summary>
/// Adapter que simula la generación de archivos.
/// En producción sería AdapterITextSharp (PDF), AdapterEPPlus (Excel), etc.
/// El sistema nunca importa las librerías directamente.
/// </summary>
public class AdapterGeneradorSimulado : IGeneradorArchivo
{
    private readonly string _formato;

    public AdapterGeneradorSimulado(string formato)
        => _formato = formato;

    public string Generar(Dictionary<string, object> contenido, string ruta)
    {
        Console.WriteLine($"    [Adapter] Generando {_formato} en {ruta}");
        // Aquí iría: new PdfWriter(ruta)... o new ExcelPackage()...
        return ruta;
    }
}

/// <summary>
/// Adapter para iTextSharp (PDF).
/// Si se cambia a PdfSharp, solo cambia este Adapter.
/// El resto del sistema no nota la diferencia.
/// </summary>
public class AdapterITextSharp : IGeneradorArchivo
{
    public string Generar(Dictionary<string, object> contenido, string ruta)
    {
        // using iText.Kernel.Pdf;
        // using var writer = new PdfWriter(ruta);
        // using var pdf = new PdfDocument(writer);
        // ...
        Console.WriteLine($"    [Adapter-iTextSharp] PDF generado en {ruta}");
        return ruta;
    }
}

// ─────────────────────────────────────────────────────────────────────────────
// Composite — reportes simples y consolidados bajo la misma interfaz
// ─────────────────────────────────────────────────────────────────────────────

/// <summary>
/// Hoja del árbol Composite.
/// Envuelve un Reporte individual y expone IComponenteReporte.
/// </summary>
public class ReporteSimpleComponente : IComponenteReporte
{
    private readonly Reporte _reporte;

    public ReporteSimpleComponente(Reporte reporte)
        => _reporte = reporte;

    public Dictionary<string, object> ObtenerContenido() => _reporte.Contenido;
    public string ObtenerTitulo()   => _reporte.Titulo;
    public int    ObtenerTamanio()  => _reporte.Contenido.ToString()?.Length ?? 0;
}

/// <summary>
/// Nodo del árbol Composite.
/// Agrupa múltiples componentes (simples u otros consolidados)
/// y se comporta exactamente igual que un reporte simple desde afuera.
///
/// Caso de uso: consolidado nacional que agrupa todas las sucursales.
/// </summary>
public class ReporteConsolidado : IComponenteReporte
{
    private readonly string _titulo;
    private readonly List<IComponenteReporte> _hijos = new();

    public ReporteConsolidado(string titulo)
        => _titulo = titulo;

    public ReporteConsolidado Agregar(IComponenteReporte componente)
    {
        _hijos.Add(componente);
        return this;   // fluent API
    }

    public void Eliminar(IComponenteReporte componente)
        => _hijos.Remove(componente);

    public int Count => _hijos.Count;

    public string ObtenerTitulo() => _titulo;

    public Dictionary<string, object> ObtenerContenido()
    {
        return new Dictionary<string, object>
        {
            ["titulo"]       = _titulo,
            ["secciones"]    = _hijos.Select(h => new Dictionary<string, object>
            {
                ["origen"] = h.ObtenerTitulo(),
                ["datos"]  = h.ObtenerContenido(),
            }).ToList(),
            ["total_hijos"]  = _hijos.Count,
        };
    }

    public int ObtenerTamanio()
        => _hijos.Sum(h => h.ObtenerTamanio());
}
