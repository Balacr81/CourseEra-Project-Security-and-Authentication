using System.ComponentModel.DataAnnotations;

namespace MyApp.Validators
{
    // Manual validator helper using Validator.TryValidateObject
    // We use manual validation to demonstrate structured error responses
    // instead of relying solely on framework model binding.
    public static class InputValidator
    {
        public static bool TryValidate(object instance, out IDictionary<string, string[]> errors)
        {
            var validationResults = new List<ValidationResult>();
            var ctx = new ValidationContext(instance, serviceProvider: null, items: null);

            // ValidateAllProperties = true ensures that every attribute is evaluated.
            var isValid = Validator.TryValidateObject(instance, ctx, validationResults, validateAllProperties: true);

            errors = validationResults
                .SelectMany(vr =>
                    vr.MemberNames.DefaultIfEmpty(string.Empty)
                      .Select(member => new { member = string.IsNullOrEmpty(member) ? "__global__" : member, message = vr.ErrorMessage ?? string.Empty }))
                .GroupBy(x => x.member)
                .ToDictionary(g => g.Key, g => g.Select(x => x.message).ToArray());

            return isValid;
        }
    }
}