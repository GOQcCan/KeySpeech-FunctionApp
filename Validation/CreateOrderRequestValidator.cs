using Keyspeech.FunctionApp.Models;
using KeySpeech.FunctionApp.Validation;

namespace Keyspeech.FunctionApp.Validation;

public class CreateOrderRequestValidator : IValidator<CreateOrderRequest>
{
    public ValidationResult Validate(CreateOrderRequest? instance)
    {
        var errors = new List<string>();

        if (instance == null)
        {
            errors.Add("Request cannot be null");
            return ValidationResult.Failure([.. errors]);
        }

        if (string.IsNullOrWhiteSpace(instance.HardwareId))
        {
            errors.Add("HardwareId is required");
        }
        else if (!TrialRequestValidator.HwidPattern().IsMatch(instance.HardwareId.Trim()))
        {
            errors.Add("HardwareId must be a valid HWID");
        }

        return errors.Count == 0 
            ? ValidationResult.Success() 
            : ValidationResult.Failure([.. errors]);
    }
}
