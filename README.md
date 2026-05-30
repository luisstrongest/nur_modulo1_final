# FinanTechCS

Aplicacion de consola en C# (.NET 8) para demostrar patrones de diseno (GOF + SOLID) en un sistema de reportes financieros.

## Requisitos

- .NET SDK 8.0 o superior

Verificar version instalada:

```bash
dotnet --version
```

## Como ejecutar

Desde la raiz del proyecto (donde esta `FinanTechCS.csproj`):

```bash
dotnet run
```

## Compilar sin ejecutar (opcional)

```bash
dotnet build
```

## Ejecutar el binario compilado (opcional)

Despues de compilar, puedes ejecutar:

```bash
./bin/Debug/net8.0/FinanTechCS
```

En PowerShell de Windows tambien puedes usar:

```powershell
.\bin\Debug\net8.0\FinanTechCS.exe
```

## Estructura general

- `Program.cs`: punto de entrada y escenarios de ejemplo.
- `Comportamiento/`: patrones de comportamiento.
- `Creacionales/`: patrones creacionales.
- `Estructurales/`: patrones estructurales.
- `Interfaces/`: contratos e interfaces del sistema.
