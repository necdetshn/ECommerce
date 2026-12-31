using ECommerce.Business.Results;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Business.Validators;

public static class ModelValidator
{
    public static Result Validate<T>(T model)
        where T : class
    {
        if (model is null)
            return Result.Failure("Model boş olamaz.");

        var context = new ValidationContext(model);

        var errors = new List<ValidationResult>();

        bool isValid = Validator.TryValidateObject(
            model, context, errors, true);

        if (!isValid)
            return Result.Failure(errors.First().ErrorMessage ?? "Doğrulama hatası.");

        return Result.Success("Doğrulama başarılı.");
    }
}