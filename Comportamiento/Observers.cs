// =============================================================================
// Comportamiento/Observers.cs
// =============================================================================
// Patrón Observer — notificaciones desacopladas de eventos del pipeline.
//
// SRP: el pipeline no sabe quién escucha sus eventos.
// OCP: agregar un nuevo tipo de notificación = nueva clase IObserver.
// DIP: el observable depende de IObserver, nunca de clases concretas.
// =============================================================================

namespace FinanTech.Comportamiento;

using FinanTech.Interfaces;

/// <summary>
/// Sujeto observable. Mantiene la lista de suscriptores
/// y los notifica cuando ocurre un evento del pipeline.
/// </summary>
public class GestorEventos : IObservable
{
    private readonly List<IObserver> _observers = new();

    public void Suscribir(IObserver observer)
    {
        if (!_observers.Contains(observer))
            _observers.Add(observer);
    }

    public void Desuscribir(IObserver observer)
        => _observers.Remove(observer);

    public void Notificar(string evento, Reporte reporte, string detalle = "")
    {
        foreach (var obs in _observers)
            obs.Actualizar(evento, reporte, detalle);
    }
}

// ─────────────────────────────────────────────────────────────────────────────
// Observers concretos
// ─────────────────────────────────────────────────────────────────────────────

/// <summary>Registra todos los eventos en consola con timestamp.</summary>
public class LogObserver : IObserver
{
    public void Actualizar(string evento, Reporte reporte, string detalle = "")
    {
        var ts = DateTime.Now.ToString("HH:mm:ss");
        Console.WriteLine($"  [LOG {ts}] {evento.ToUpper()} | {reporte} | {detalle}");
    }
}

/// <summary>
/// Registra eventos en una bitácora interna.
/// Solo le interesan los eventos de reportes de tipo Auditor.
/// </summary>
public class AuditoriaObserver : IObserver
{
    private readonly List<(DateTime Ts, string Evento, string Reporte, string Detalle)> _bitacora = new();

    public void Actualizar(string evento, Reporte reporte, string detalle = "")
    {
        if (reporte.TipoUsuario != "Auditor") return;

        _bitacora.Add((DateTime.Now, evento, reporte.ToString(), detalle));
        Console.WriteLine($"  [AUDITORÍA] Evento registrado en bitácora: {evento}");
    }

    public IReadOnlyList<(DateTime Ts, string Evento, string Reporte, string Detalle)>
        ObtenerBitacora() => _bitacora.AsReadOnly();
}

/// <summary>Emite alertas cuando un reporte falla en la entrega.</summary>
public class AlertaObserver : IObserver
{
    public void Actualizar(string evento, Reporte reporte, string detalle = "")
    {
        if (evento == "ENTREGA_FALLIDA")
            Console.WriteLine($"  🚨 [ALERTA] Fallo en entrega de {reporte}. Detalle: {detalle}");
    }
}
