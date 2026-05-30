// =============================================================================
// Program.cs — FinanTech Solutions · Sistema de Reportes Automáticos
// =============================================================================
// Punto de entrada de la aplicación de consola.
// Demuestra los 6 escenarios que ejercitan todos los patrones implementados.
//
// Ejecutar:
//   dotnet run
// =============================================================================

using FinanTech.Interfaces;
using FinanTech.Creacionales;
using FinanTech.Estructurales;
using FinanTech.Comportamiento;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// ─────────────────────────────────────────────────────────────────────────────
// Configurar el sistema (Facade + Observers)
// ─────────────────────────────────────────────────────────────────────────────

var facade        = new SistemaReportesFacade();
var logObs        = new LogObserver();
var auditoriaObs  = new AuditoriaObserver();
var alertaObs     = new AlertaObserver();

facade.SuscribirObserver(logObs);
facade.SuscribirObserver(auditoriaObs);
facade.SuscribirObserver(alertaObs);

// ─────────────────────────────────────────────────────────────────────────────
// Datos de prueba
// ─────────────────────────────────────────────────────────────────────────────

static DatosFinancieros DatosCentral() => new(
    Periodo       : "Q1-2024",
    Sucursal      : "Central",
    Kpis          :
    [
        new() { ["nombre"] = "ROE",       ["valor"] = 18.4,  ["unidad"] = "%" },
        new() { ["nombre"] = "ROA",       ["valor"] = 2.1,   ["unidad"] = "%" },
        new() { ["nombre"] = "Liquidez",  ["valor"] = 1.35,  ["unidad"] = "ratio" },
        new() { ["nombre"] = "Morosidad", ["valor"] = 3.2,   ["unidad"] = "%" },
    ],
    Transacciones :
    [
        new() { ["id"] = "TXN-001", ["monto"] = 150_000, ["tipo"] = "Crédito" },
        new() { ["id"] = "TXN-002", ["monto"] = 87_500,  ["tipo"] = "Débito"  },
        new() { ["id"] = "TXN-003", ["monto"] = 320_000, ["tipo"] = "Transferencia" },
    ],
    Series        :
    [
        new() { ["mes"] = "Enero",   ["ingresos"] = 820_000, ["egresos"] = 610_000 },
        new() { ["mes"] = "Febrero", ["ingresos"] = 870_000, ["egresos"] = 590_000 },
        new() { ["mes"] = "Marzo",   ["ingresos"] = 910_000, ["egresos"] = 650_000 },
    ],
    Metadata      : new()
    {
        ["tendencia"] = "Alza sostenida",
        ["timestamp"] = "2024-04-01T08:00:00Z",
        ["outliers"]  = new List<object> { "Pico de ingresos en Marzo" },
    }
);

static DatosFinancieros DatosSucursal(string nombre)
{
    var base_ = DatosCentral();
    return base_ with { Sucursal = nombre, Periodo = $"Q1-2024-{nombre}" };
}

// ─────────────────────────────────────────────────────────────────────────────
// Banner principal
// ─────────────────────────────────────────────────────────────────────────────

Console.WriteLine();
Console.WriteLine(new string('=', 60));
Console.WriteLine("  FINANTECH SOLUTIONS — Sistema de Reportes Automáticos");
Console.WriteLine("  Patrones de diseño GOF + Principios SOLID — C# .NET 8");
Console.WriteLine(new string('=', 60));

// ─────────────────────────────────────────────────────────────────────────────
// Escenario 1 — Reporte Ejecutivo básico
// Patrones: Abstract Factory · Strategy · Factory Method · Chain · Observer
// ─────────────────────────────────────────────────────────────────────────────

Console.WriteLine("\n" + new string('█', 60));
Console.WriteLine("█  ESCENARIO 1: Reporte Ejecutivo (sin transformaciones)");
Console.WriteLine(new string('█', 60));

facade.Generar(
    datos        : DatosCentral(),
    tipoUsuario  : "Ejecutivo"
);

// ─────────────────────────────────────────────────────────────────────────────
// Escenario 2 — Reporte Auditor con múltiples Decoradores
// Patrones: todos los del escenario 1 + Decorator (3 capas apiladas)
// ─────────────────────────────────────────────────────────────────────────────

Console.WriteLine("\n" + new string('█', 60));
Console.WriteLine("█  ESCENARIO 2: Auditor con encabezado + marca de agua + cifrado");
Console.WriteLine(new string('█', 60));

facade.Generar(
    datos             : DatosCentral(),
    tipoUsuario       : "Auditor",
    transformaciones  : ["encabezado", "marca_agua", "cifrado"]
);

// ─────────────────────────────────────────────────────────────────────────────
// Escenario 3 — Analista con compresión para API de BI
// Demuestra que las transformaciones son intercambiables y combinables
// ─────────────────────────────────────────────────────────────────────────────

Console.WriteLine("\n" + new string('█', 60));
Console.WriteLine("█  ESCENARIO 3: Analista con compresión GZip");
Console.WriteLine(new string('█', 60));

facade.Generar(
    datos             : DatosCentral(),
    tipoUsuario       : "Analista",
    transformaciones  : ["encabezado", "compresion"]
);

// ─────────────────────────────────────────────────────────────────────────────
// Escenario 4 — Gerente Regional: cadena de entrega correo → carpeta
// Demuestra Chain of Responsibility configurada dentro de la Abstract Factory
// ─────────────────────────────────────────────────────────────────────────────

Console.WriteLine("\n" + new string('█', 60));
Console.WriteLine("█  ESCENARIO 4: Gerente Regional — cadena de entrega doble");
Console.WriteLine(new string('█', 60));

facade.Generar(
    datos             : DatosSucursal("Norte"),
    tipoUsuario       : "Gerente",
    transformaciones  : ["encabezado"]
);

// ─────────────────────────────────────────────────────────────────────────────
// Escenario 5 — Consolidado Nacional (Composite)
// Tres sucursales, tres tipos de usuario, tratados de forma uniforme
// ─────────────────────────────────────────────────────────────────────────────

Console.WriteLine("\n" + new string('█', 60));
Console.WriteLine("█  ESCENARIO 5: Consolidado Nacional — Composite");
Console.WriteLine(new string('█', 60));

var reportesConsolidados = facade.GenerarConsolidado(
    lista: new()
    {
        (DatosSucursal("Norte"), "Ejecutivo"),
        (DatosSucursal("Sur"),   "Auditor"),
        (DatosSucursal("Este"),  "Analista"),
    },
    tituloGlobal     : "Consolidado Nacional Q1-2024",
    transformaciones : ["encabezado"]
);

// Usar el Composite para tratar los reportes de forma uniforme
var consolidado = new ReporteConsolidado("Consolidado Nacional Q1-2024");
foreach (var r in reportesConsolidados)
    consolidado.Agregar(new ReporteSimpleComponente(r));

Console.WriteLine($"\n  [Composite] Título   : {consolidado.ObtenerTitulo()}");
Console.WriteLine($"  [Composite] Secciones: {consolidado.Count}");
Console.WriteLine($"  [Composite] Tamaño   : {consolidado.ObtenerTamanio()} chars");

// ─────────────────────────────────────────────────────────────────────────────
// Escenario 6 — Chain of Responsibility configurada manualmente (Compliance)
// Demuestra que los handlers son completamente intercambiables
// y que la Facade acepta fábricas por inyección (DIP)
// ─────────────────────────────────────────────────────────────────────────────

Console.WriteLine("\n" + new string('█', 60));
Console.WriteLine("█  ESCENARIO 6: Compliance — cadena manual correo → carpeta → API");
Console.WriteLine(new string('█', 60));

// Cadena personalizada construida fuera de la fábrica por defecto
var correo  = new CorreoHandler("compliance@finantech.com");
var carpeta = new CarpetaHandler("/reportes/compliance/");
var api     = new ApiHandler("https://regulador.gov/api/reportes");
correo.SetSiguiente(carpeta).SetSiguiente(api);

// Override de la fábrica para inyectar nuestra cadena personalizada
facade.Generar(
    datos             : DatosCentral(),
    tipoUsuario       : "Auditor",
    transformaciones  : ["encabezado", "cifrado"],
    fabricaOverride   : new ComplianceFactory(correo)
);

// ─────────────────────────────────────────────────────────────────────────────
// Escenario 7 — Singleton: verificar que SMTP reutiliza la conexión
// ─────────────────────────────────────────────────────────────────────────────

Console.WriteLine("\n" + new string('█', 60));
Console.WriteLine("█  ESCENARIO 7: Singleton SMTP — reutilización de conexión");
Console.WriteLine(new string('█', 60));

Console.WriteLine("\n  Solicitud 1:");
var smtp1 = ConexionSmtp.Instancia;
smtp1.Conectar();

Console.WriteLine("\n  Solicitud 2 (misma instancia):");
var smtp2 = ConexionSmtp.Instancia;
smtp2.Conectar();   // debe reutilizar, no reconectar

Console.WriteLine($"\n  ¿smtp1 == smtp2? {ReferenceEquals(smtp1, smtp2)}");

// ─────────────────────────────────────────────────────────────────────────────
// Escenario 8 — Builder: construcción paso a paso
// ─────────────────────────────────────────────────────────────────────────────

Console.WriteLine("\n" + new string('█', 60));
Console.WriteLine("█  ESCENARIO 8: Builder — construcción paso a paso del reporte");
Console.WriteLine(new string('█', 60));

var builder  = new ReporteContenidoBuilder();
var director = new DirectorEjecutivo();
var datos_   = DatosCentral();

var contenidoBuilder = director.Construir(builder, datos_);
Console.WriteLine($"\n  [Builder] Contenido construido:");
Console.WriteLine($"    Título   : {contenidoBuilder["titulo"]}");
Console.WriteLine($"    KPIs     : {((List<Dictionary<string, object>>)contenidoBuilder["kpis"]).Count} indicadores");
Console.WriteLine($"    Tendencia: {((Dictionary<string, object>)contenidoBuilder["metadata"])["tendencia"]}");

// ─────────────────────────────────────────────────────────────────────────────
// Bitácora de auditoría (Observer)
// ─────────────────────────────────────────────────────────────────────────────

Console.WriteLine("\n" + new string('=', 60));
Console.WriteLine("  BITÁCORA DE AUDITORÍA (Observer — AuditoriaObserver)");
Console.WriteLine(new string('=', 60));

foreach (var (ts, evento, reporte, detalle) in auditoriaObs.ObtenerBitacora())
    Console.WriteLine($"  {ts:HH:mm:ss} | {evento,-22} | {reporte}");

Console.WriteLine("\n" + new string('=', 60));
Console.WriteLine("  Sistema finalizado correctamente.");
Console.WriteLine(new string('=', 60) + "\n");


// ─────────────────────────────────────────────────────────────────────────────
// Clases auxiliares del escenario 6 (inline para simplicidad)
// ─────────────────────────────────────────────────────────────────────────────

/// <summary>
/// Fábrica de Compliance — extiende PerfilAuditorFactory
/// sobrescribiendo solo el handler.
/// Demuestra OCP + LSP: extensión sin modificación.
/// </summary>
class ComplianceFactory : PerfilAuditorFactory
{
    private readonly IEntregaHandler _handlerPersonalizado;

    public ComplianceFactory(IEntregaHandler handler)
        => _handlerPersonalizado = handler;

    public override IEntregaHandler CrearHandler()
        => _handlerPersonalizado;
}
