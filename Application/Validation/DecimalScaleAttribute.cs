using System.ComponentModel.DataAnnotations;

namespace Application.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class DecimalScaleAttribute(int scale) : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        return value is decimal number && decimal.Round(number, scale) == number;
    }

    public override string FormatErrorMessage(string name)
    {
        return ErrorMessage ?? $"{name} cannot have more than {scale} decimal places.";
    }
}
