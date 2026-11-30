using System.Globalization;
using System.Text.Json;

namespace CityReport.Infrastructure.Location;

public static class JsonElementExtensions
{
    public static double ReadDouble(this JsonElement element) =>
        element.ValueKind == JsonValueKind.Number
            ? element.GetDouble()
            : double.Parse(element.GetString()!, CultureInfo.InvariantCulture);

    public static double? ReadNullableDouble(this JsonElement element) =>
        element.ValueKind is JsonValueKind.Number or JsonValueKind.String ? element.ReadDouble() : null;
}
