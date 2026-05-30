// =============================================================================
// Creacionales/Factories.cs
// =============================================================================
// Patrón Singleton     — instancia única de recursos compartidos (SMTP).
// Patrón Builder       — construcción paso a paso del contenido del reporte.
// Patrón Factory Method — creación del Reporte en el formato correcto.
//
// SRP: cada fábrica solo sabe construir su formato.
// OCP: agregar "PowerPointFactory" = nueva clase, nada más.
// DIP: el cliente depende de IReporteFactory, no de clases concretas.
// =============================================================================

namespace FinanTech.Creacionales;

using FinanTech.Interfaces;

// ─────────────────────────────────────────────────────────────────────────────
// Singleton — conexión SMTP compartida (thread-safe)
// ─────────────────────────────────────────────────────────────────────────────

/// <summary>
/// Singleton thread-safe para la conexión SMTP.
/// Garantiza que solo exista una instancia en todo el proceso.
/// Evita abrir cientos de conexiones bajo carga de reportes masivos.
/// Usa Lazy&lt;T&gt; de .NET — thread-safe por diseño del runtime.
/// </summary>
public sealed class ConexionSmtp
{
    // Lazy<T> garantiza inicialización única y thread-safe sin locks manuales
    private static readonly Lazy<ConexionSmtp> _instancia =
        new(() => new ConexionSmtp());

    private bool _conectado = false;

    private ConexionSmtp() { }  // constructor privado — nadie puede hacer new

    public static ConexionSmtp Instancia => _instancia.Value;

    public void Conectar(string host = "smtp.finantech.com", int port = 587)
    {
        if (!_conectado)
        {
            Console.WriteLine($"    [SMTP] Conexión establecida con {host}:{port}");
            _conectado = true;
        }
        else
        {
            Console.WriteLine("    [SMTP] Reutilizando conexión existente");
        }
    }

    public void Enviar(string destinatario, string asunto)
    {
        if (!_conectado) Conectar();
        Console.WriteLine($"    [SMTP] Enviando a {destinatario}: '{asunto}'");
    }
}

// ─────────────────────────────────────────────────────────────────────────────
// Builder — construcción paso a paso del contenido del reporte
// ─────────────────────────────────────────────────────────────────────────────

/// <summary>
/// Builder para el contenido enriquecido del reporte.
/// Permite construir el objeto progresivamente sin constructores inflados.
/// Fluent API: cada método retorna this para encadenamiento.
/// </summary>
public class ReporteContenidoBuilder
{
    private readonly Dictionary<string, object> _contenido = new();

    public ReporteContenidoBuilder ConTitulo(string titulo)
    {
        _contenido["titulo"] = titulo;
        return this;
    }

    public ReporteContenidoBuilder ConKpis(List<Dictionary<string, object>> kpis)
    {
        _contenido["kpis"] = kpis;
        return this;
    }

    public ReporteContenidoBuilder ConTransacciones(List<Dictionary<string, object>> txns)
    {
        _contenido["transacciones"] = txns;
        return this;
    }

    public ReporteContenidoBuilder ConSeries(List<Dictionary<string, object>> series)
    {
        _contenido["series"] = series;
        return this;
    }

    public ReporteContenidoBuilder ConGraficas(bool activar = true)
    {
        _contenido["graficas"] = activar;
        return this;
    }

    public ReporteContenidoBuilder ConFirma(string firmante)
    {
        _contenido["firma"] = firmante;
        return this;
    }

    public ReporteContenidoBuilder ConMetadata(string clave, object valor)
    {
        if (!_contenido.ContainsKey("metadata"))
            _contenido["metadata"] = new Dictionary<string, object>();

        ((Dictionary<string, object>)_contenido["metadata"])[clave] = valor;
        return this;
    }

    public Dictionary<string, object> Construir()
    {
        if (!_contenido.ContainsKey("titulo"))
            throw new InvalidOperationException("El reporte requiere al menos un título.");

        return new Dictionary<string, object>(_contenido);
    }

    public ReporteContenidoBuilder Reset()
    {
        _contenido.Clear();
        return this;
    }
}

/// <summary>Director que encapsula la secuencia estándar para reportes ejecutivos.</summary>
public class DirectorEjecutivo
{
    public Dictionary<string, object> Construir(
        ReporteContenidoBuilder builder,
        DatosFinancieros datos)
    {
        return builder
            .Reset()
            .ConTitulo($"Resumen Ejecutivo — {datos.Periodo}")
            .ConKpis(datos.Kpis.Take(3).ToList())
            .ConMetadata("tendencia", datos.Metadata.GetValueOrDefault("tendencia", ""))
            .Construir();
    }
}

/// <summary>Director que encapsula la secuencia estándar para reportes de auditoría.</summary>
public class DirectorAuditor
{
    public Dictionary<string, object> Construir(
        ReporteContenidoBuilder builder,
        DatosFinancieros datos)
    {
        return builder
            .Reset()
            .ConTitulo($"Auditoría — {datos.Periodo}")
            .ConKpis(datos.Kpis)
            .ConTransacciones(datos.Transacciones)
            .ConFirma("Dpto. Auditoría Interna")
            .Construir();
    }
}

// ─────────────────────────────────────────────────────────────────────────────
// Factory Method — creación del Reporte por formato
// ─────────────────────────────────────────────────────────────────────────────

/// <summary>Crea reportes en formato PDF.</summary>
public class PdfReporteFactory : IReporteFactory
{
    public Reporte CrearReporte(Dictionary<string, object> contenido,
                                string tipoUsuario, string sucursal)
    {
        Console.WriteLine("    [PDF Factory] Generando reporte PDF...");
        return new Reporte(
            Titulo      : contenido.GetValueOrDefault("titulo", "Sin título")!.ToString()!,
            Contenido   : contenido,
            Formato     : "PDF",
            TipoUsuario : tipoUsuario,
            Sucursal    : sucursal
        );
    }
}

/// <summary>Crea reportes en formato Excel con hojas y congelación de filas.</summary>
public class ExcelReporteFactory : IReporteFactory
{
    public Reporte CrearReporte(Dictionary<string, object> contenido,
                                string tipoUsuario, string sucursal)
    {
        Console.WriteLine("    [Excel Factory] Generando reporte Excel...");
        var contenidoExcel = new Dictionary<string, object>(contenido)
        {
            ["_opciones"] = new { freeze_rows = 1, hoja = "Financiero" }
        };
        return new Reporte(
            Titulo      : contenido.GetValueOrDefault("titulo", "Sin título")!.ToString()!,
            Contenido   : contenidoExcel,
            Formato     : "Excel",
            TipoUsuario : tipoUsuario,
            Sucursal    : sucursal
        );
    }
}

/// <summary>Crea reportes en formato CSV con delimitador configurable.</summary>
public class CsvReporteFactory : IReporteFactory
{
    private readonly string _delimitador;

    public CsvReporteFactory(string delimitador = ";")
        => _delimitador = delimitador;

    public Reporte CrearReporte(Dictionary<string, object> contenido,
                                string tipoUsuario, string sucursal)
    {
        Console.WriteLine("    [CSV Factory] Generando reporte CSV...");
        var contenidoCsv = new Dictionary<string, object>(contenido)
        {
            ["_delimitador"] = _delimitador
        };
        return new Reporte(
            Titulo      : contenido.GetValueOrDefault("titulo", "Sin título")!.ToString()!,
            Contenido   : contenidoCsv,
            Formato     : "CSV",
            TipoUsuario : tipoUsuario,
            Sucursal    : sucursal
        );
    }
}
