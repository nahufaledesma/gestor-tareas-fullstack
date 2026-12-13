using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace GestorTareas.Api.Data;

// Un ValueConverter tiene dos funciones: cómo se transforma el valor al GUARDAR (C# -> BD)
// y cómo se transforma al LEER (BD -> C#).
public class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
    // Al guardar: una fecha "Local" se pasa a UTC; una "Unspecified" se asume que ya es UTC.
    v => v.Kind == DateTimeKind.Local ? v.ToUniversalTime() : DateTime.SpecifyKind(v, DateTimeKind.Utc),
    // Al leer: el valor de la BD ya es UTC, solo le ponemos la marca para que el JSON incluya la "Z".
    v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
