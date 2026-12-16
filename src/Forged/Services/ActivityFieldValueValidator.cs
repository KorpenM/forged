
using System.Globalization;
using Forged.Models.Activity;

namespace Forged.Services;

public static class ActivityFieldValueValidator
{
    private const int MaximumTextLength = 4000;

    public static bool TryValidate(
        ActivityField field,
        string? value,
        out string error)
    {
        error = string.Empty;
        value ??= string.Empty;

        value = value.Trim();

        if (field.IsRequired && string.IsNullOrWhiteSpace(value))
        {
            error = $"{field.Label} är obligatoriskt.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(value))
            return true;

        if (value.Length > MaximumTextLength)
        {
            error = $"{field.Label} får innehålla högst {MaximumTextLength} tecken.";
            return false;
        }

        switch (field.FieldType)
        {
            case "Text":
                return true;

            case "Number":
                if (!decimal.TryParse(
                    value,
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out _))
                {
                    error = $"{field.Label} måste vara ett giltigt tal.";
                    return false;
                }

                return true;

            case "Duration":
                if (!TimeSpan.TryParse(
                    value,
                    CultureInfo.InvariantCulture,
                    out var duration) ||
                    duration < TimeSpan.Zero)
                {
                    error = $"{field.Label} måste vara en giltig positiv tidslängd.";
                    return false;
                }

                return true;

            case "Date":
                if (!DateOnly.TryParse(
                    value,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out _))
                {
                    error = $"{field.Label} måste vara ett giltigt datum.";
                    return false;
                }

                return true;

            case "Boolean":
                if (!bool.TryParse(value, out _))
                {
                    error = $"{field.Label} måste vara ett giltigt ja/nej-värde.";
                    return false;
                }

                return true;

            default:
                error = $"Fälttypen '{field.FieldType}' stöds inte.";
                return false;
        }
    }
}
