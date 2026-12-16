using System.Globalization;
using Forged.Models.Activity;

namespace Forged.Services;

public static class ActivityFieldValueValidator
{
    public static bool TryValidate(
        ActivityField field,
        string? value,
        out string error)
    {
        error = "";
        value ??= "";

        if (value.Length > 4000)
        {
            error = $"Fältet '{field.Label}' får innehålla högst 4000 tecken.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(value))
        {
            if (field.IsRequired)
            {
                error = $"Fältet '{field.Label}' är obligatoriskt.";
                return false;
            }

            return true;
        }

        switch (field.FieldType)
        {
            case "Number":
                if (!decimal.TryParse(
                    value,
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out _))
                {
                    error = $"Fältet '{field.Label}' måste innehålla ett giltigt tal.";
                    return false;
                }
                break;

            case "Duration":
                if (!TimeSpan.TryParse(value, CultureInfo.InvariantCulture, out _))
                {
                    error = $"Fältet '{field.Label}' måste anges som en giltig tid, till exempel 00:45:00.";
                    return false;
                }
                break;

            case "Date":
                if (!DateOnly.TryParse(value, CultureInfo.InvariantCulture, out _))
                {
                    error = $"Fältet '{field.Label}' måste innehålla ett giltigt datum.";
                    return false;
                }
                break;

            case "Boolean":
                if (!bool.TryParse(value, out var booleanValue))
                {
                    error = $"Fältet '{field.Label}' måste vara Ja eller Nej.";
                    return false;
                }

                if (field.IsRequired && !booleanValue)
                {
                    error = $"Fältet '{field.Label}' måste vara markerat.";
                    return false;
                }
                break;

            case "Text":
            default:
                break;
        }

        return true;
    }
}