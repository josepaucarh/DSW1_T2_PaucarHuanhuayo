using System.ComponentModel.DataAnnotations;
namespace DSW1_T2_Paucar.Models;
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class AnioValidoAttribute : ValidationAttribute
{
    public override bool IsValid(object? value) =>
        value is not null && int.TryParse(value.ToString(), out int anio)
        && anio >= 1900 && anio <= DateTime.Now.Year + 1;
    public override string FormatErrorMessage(string name) => $"{name} debe estar entre 1900 y {DateTime.Now.Year + 1}.";
}
