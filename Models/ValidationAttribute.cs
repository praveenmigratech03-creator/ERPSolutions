using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

public class NotEmptyOrDefaultAttribute : ValidationAttribute
{
    private readonly string _invalidValue;
    public NotEmptyOrDefaultAttribute(string invalidValue = "")
    {
        _invalidValue = invalidValue;
    }

    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        if (value == null)
            return new ValidationResult(ErrorMessage ?? "Field is required");

        if (value is IEnumerable<string> list)
        {
            if (!list.Any() || list.All(x => string.IsNullOrEmpty(x) || x == _invalidValue))
                return new ValidationResult(ErrorMessage ?? "Please select at least one valid option");
        }

        return ValidationResult.Success;
    }
}