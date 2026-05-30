// =============================================================================
// Estructurales/Facade.cs
// =============================================================================
// Patrón Facade — interfaz unificada que oculta la complejidad interna.
//
// Sin Facade, el cliente necesitaría coordinar:
//   IPerfilFactory → Strategy → Builder → Decorator(s) → Factory → Handler → Observer
//
// Con Facade, el cliente hace una sola llamada:
//   facade.Generar(datos, "Auditor", new[]{"encabezado", "cifrado"})
//
// SRP: la Facade solo orquesta; no implementa ninguna lógica de negocio.
// DIP: depende de las interfaces abstractas, nunca de clases concretas.
// OCP: el registro de transformaciones permite agregar nuevas sin tocar la Facade.
// =============================================================================

namespace FinanTech.Estructurales;

using FinanTech.Interfaces;
using FinanTech.Creacionales;
using FinanTech.Comportamiento;

/// <summary>
/// Fachada principal del sistema FinanTech.
///
/// Coordina el pipeline completo:
///   1. Obtiene la familia de objetos del perfil (Abstract Factory)
///   2. Procesa los datos                        (Strategy)
///   3. Aplica transformaciones opcionales       (Decorator)
///   4. Genera el archivo en el formato correcto (Factory Method)
///   5. Entrega por el canal configurado         (Chain of Responsibility)
///   6. Notifica a los observadores              (Observer)
/// </summary>
public sealed class SistemaReportesFacade
{
    private readonly GestorEventos _gestorEventos = new();

    // Registro de transformaciones disponibles — OCP: agregar sin modificar Facade
    private readonly Dictionary<string, Func<ITransformador, ITransformador>> _transformaciones =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["encabezado"] = inner => new DecoradorEncabezado(inner),
            ["marca_agua"] = inner => new DecoradorMarcaDeAgua(inner),
            ["cifrado"]    = inner => new DecoradorCifrado(inner),
            ["compresion"] = inner => new DecoradorCompresion(inner),
        };

    // ── API pública ───────────────────────────────────────────────────────────

    public void SuscribirObserver(IObserver observer)
        => _gestorEventos.Suscribir(observer);

    /// <summary>
    /// Registra una nueva transformación sin tocar el código de la Facade.
    /// Demuestra OCP: extensión pura.
    /// </summary>
    public void RegistrarTransformacion(
        string nombre,
        Func<ITransformador, ITransformador> fabrica)
    {
        _transformaciones[nombre] = fabrica;
    }

    /// <summary>
    /// Ejecuta el pipeline completo para generar y entregar un reporte.
    /// </summary>
    /// <param name="datos">Datos financieros de entrada.</param>
    /// <param name="tipoUsuario">Ejecutivo | Auditor | Analista | Gerente</param>
    /// <param name="transformaciones">
    ///   Lista ordenada de transformaciones. Ej: ["encabezado", "cifrado"]
    ///   El orden de la lista define el orden de aplicación.
    /// </param>
    /// <param name="fabricaOverride">
    ///   Permite inyectar una fábrica distinta (útil en tests o casos especiales).
    /// </param>
    /// <returns>El Reporte generado, o null si la entrega falló.</returns>
    public Reporte? Generar(
        DatosFinancieros datos,
        string           tipoUsuario,
        string[]?        transformaciones = null,
        IPerfilFactory?  fabricaOverride  = null)
    {
        Console.WriteLine($"\n{"=".PadRight(60, '=')}");
        Console.WriteLine($"  Pipeline iniciado | Usuario: {tipoUsuario} | Periodo: {datos.Periodo}");
        Console.WriteLine($"{"=".PadRight(60, '=')}");

        try
        {
            // ── Paso 1: obtener la familia de objetos (Abstract Factory) ──
            var fabrica        = fabricaOverride ?? RegistroPerfiles.ObtenerFabrica(tipoUsuario);
            var strategy       = fabrica.CrearStrategy();
            var reporteFactory = fabrica.CrearReporteFactory();
            var handler        = fabrica.CrearHandler();

            // ── Paso 2: procesar datos (Strategy) ─────────────────────────
            Console.WriteLine("\n  [1/4] Procesando datos...");
            var contenido = strategy.Procesar(datos);

            // ── Paso 3: transformaciones (Decorator) ──────────────────────
            if (transformaciones?.Length > 0)
            {
                Console.WriteLine($"\n  [2/4] Aplicando transformaciones: [{string.Join(", ", transformaciones)}]");
                contenido = AplicarTransformaciones(contenido, transformaciones);
            }
            else
            {
                Console.WriteLine("\n  [2/4] Sin transformaciones adicionales");
            }

            // ── Paso 4: generar archivo (Factory Method) ──────────────────
            Console.WriteLine("\n  [3/4] Generando reporte...");
            var reporte = reporteFactory.CrearReporte(contenido, tipoUsuario, datos.Sucursal);

            // ── Paso 5: entregar (Chain of Responsibility) ────────────────
            Console.WriteLine("\n  [4/4] Entregando reporte...");
            var exito = handler.Manejar(reporte);

            // ── Paso 6: notificar (Observer) ──────────────────────────────
            var evento  = exito ? "REPORTE_ENTREGADO" : "ENTREGA_FALLIDA";
            var detalle = exito ? "Pipeline completado" : "Todos los handlers fallaron";
            _gestorEventos.Notificar(evento, reporte, detalle);

            Console.WriteLine($"\n{"=".PadRight(60, '=')}");
            Console.WriteLine($"  Pipeline finalizado: {reporte}");
            Console.WriteLine($"{"=".PadRight(60, '=')}\n");

            return exito ? reporte : null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n  [ERROR] Pipeline fallido: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Genera múltiples reportes en paralelo y los consolida (Composite).
    /// </summary>
    public List<Reporte> GenerarConsolidado(
        List<(DatosFinancieros Datos, string TipoUsuario)> lista,
        string   tituloGlobal,
        string[]? transformaciones = null)
    {
        Console.WriteLine($"\n{"#".PadRight(60, '#')}");
        Console.WriteLine($"  CONSOLIDADO: {tituloGlobal}");
        Console.WriteLine($"{"#".PadRight(60, '#')}");

        var reportes = new List<Reporte>();
        foreach (var (datos, tipo) in lista)
        {
            var reporte = Generar(datos, tipo, transformaciones);
            if (reporte is not null)
                reportes.Add(reporte);
        }

        Console.WriteLine($"\n  ✓ Consolidado completo: {reportes.Count} reportes generados");
        return reportes;
    }

    // ── Métodos privados ──────────────────────────────────────────────────────

    private Dictionary<string, object> AplicarTransformaciones(
        Dictionary<string, object> contenido,
        string[] transformaciones)
    {
        // Construir la cadena de decoradores de adentro hacia afuera.
        // El orden de la lista es el orden de aplicación al invocar Transformar.
        ITransformador transformador = new TransformadorIdentidad();

        foreach (var nombre in transformaciones)
        {
            if (!_transformaciones.TryGetValue(nombre, out var fabrica))
            {
                var disponibles = string.Join(", ", _transformaciones.Keys);
                throw new ArgumentException(
                    $"Transformación '{nombre}' no registrada. Disponibles: {disponibles}"
                );
            }
            transformador = fabrica(transformador);
        }

        return transformador.Transformar(contenido);
    }
}
