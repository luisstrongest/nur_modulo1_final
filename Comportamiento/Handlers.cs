// =============================================================================
// Comportamiento/Handlers.cs
// =============================================================================
// Patrón Chain of Responsibility — entrega intercambiable y encadenable.
// Patrón Template Method        — esqueleto fijo del proceso de entrega.
//
// Template Method (clase base EntregaHandlerBase):
//   define el algoritmo en pasos fijos:
//     1. log de inicio
//     2. RealizarEntrega() ← método abstracto que cada subclase implementa
//     3. log de éxito / error
//   Garantiza que el logging y manejo de errores nunca se dupliquen.
//
// Chain of Responsibility (método Manejar):
//   cada handler decide si puede atender el reporte;
//   si no, delega al siguiente en la cadena.
//
// SRP: la lógica de logging vive SOLO en la clase base.
// OCP: agregar un canal nuevo = crear una subclase. Nada más.
// LSP: cualquier handler concreto puede reemplazar a otro
//      sin que el código cliente note la diferencia.
// =============================================================================

namespace FinanTech.Comportamiento;

using System.Text.Json;
using FinanTech.Interfaces;

/// <summary>
/// Clase base — implementa Template Method + Chain of Responsibility.
/// </summary>
public abstract class EntregaHandlerBase : IEntregaHandler
{
    private IEntregaHandler? _siguiente;

    // ── Chain of Responsibility ──────────────────────────────────────────────

    public IEntregaHandler SetSiguiente(IEntregaHandler handler)
    {
        _siguiente = handler;
        return handler;   // fluent API: a.SetSiguiente(b).SetSiguiente(c)
    }

    public bool Manejar(Reporte reporte)
    {
        if (PuedeManejar(reporte))
            return EjecutarEntrega(reporte);

        if (_siguiente is not null)
            return _siguiente.Manejar(reporte);

        Console.WriteLine($"  [CADENA] Ningún handler pudo entregar: {reporte}");
        return false;
    }

    /// <summary>
    /// Hook de filtro — por defecto acepta todo.
    /// Las subclases pueden sobrescribir para filtrar por formato, tipo, etc.
    /// </summary>
    protected virtual bool PuedeManejar(Reporte reporte) => true;

    // ── Template Method ──────────────────────────────────────────────────────

    /// <summary>
    /// Algoritmo fijo de entrega. Los pasos de log nunca se duplican.
    /// Solo RealizarEntrega() varía por subclase.
    /// </summary>
    private bool EjecutarEntrega(Reporte reporte)
    {
        var ts = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        Console.WriteLine($"  [{ts}] Iniciando entrega → {GetType().Name}: {reporte}");
        try
        {
            RealizarEntrega(reporte);   // ← paso variable (hook abstracto)
            Console.WriteLine($"  [{ts}] Entrega exitosa");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  [{ts}] Falló la entrega: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Hook abstracto: cada subclase implementa SOLO su mecanismo de entrega.
    /// El log, try/catch y propagación ya están resueltos en EjecutarEntrega.
    /// </summary>
    protected abstract void RealizarEntrega(Reporte reporte);
}

// ─────────────────────────────────────────────────────────────────────────────
// Handlers concretos — OCP: agregar uno nuevo no toca los existentes
// ─────────────────────────────────────────────────────────────────────────────

/// <summary>Entrega el reporte por correo electrónico (simulado).</summary>
public class CorreoHandler : EntregaHandlerBase
{
    private readonly string _destinatario;

    public CorreoHandler(string destinatario)
        => _destinatario = destinatario;

    protected override void RealizarEntrega(Reporte reporte)
    {
        // En producción: smtpClient.Send(new MailMessage(...))
        Console.WriteLine($"     Correo enviado a {_destinatario}: {reporte.Titulo}");
    }
}

/// <summary>Guarda el reporte en una carpeta compartida (simulado).</summary>
public class CarpetaHandler : EntregaHandlerBase
{
    private readonly string _ruta;

    public CarpetaHandler(string ruta = "/reportes/salida/")
        => _ruta = ruta;

    protected override void RealizarEntrega(Reporte reporte)
    {
        var nombre = $"{reporte.TipoUsuario}_{reporte.Titulo[..Math.Min(20, reporte.Titulo.Length)]}.{reporte.Formato.ToLower()}";
        Console.WriteLine($"     Guardado en {_ruta}{nombre}");
    }
}

/// <summary>Envía el reporte a un endpoint REST (simulado).</summary>
public class ApiHandler : EntregaHandlerBase
{
    private readonly string _endpoint;

    public ApiHandler(string endpoint)
        => _endpoint = endpoint;

    protected override void RealizarEntrega(Reporte reporte)
    {
        var payload = JsonSerializer.Serialize(new
        {
            titulo       = reporte.Titulo,
            formato      = reporte.Formato,
            tipo_usuario = reporte.TipoUsuario,
        });
        Console.WriteLine($"      POST {_endpoint} → {payload}");
    }
}

/// <summary>
/// Canal SFTP — agregado sin tocar nada existente.
/// Demuestra OCP: extensión pura sin modificación.
/// </summary>
public class SftpHandler : EntregaHandlerBase
{
    private readonly string _host;
    private readonly string _rutaRemota;

    public SftpHandler(string host, string rutaRemota)
    {
        _host       = host;
        _rutaRemota = rutaRemota;
    }

    protected override void RealizarEntrega(Reporte reporte)
        => Console.WriteLine($"     SFTP upload → {_host}:{_rutaRemota}/{reporte.Titulo}");
}
