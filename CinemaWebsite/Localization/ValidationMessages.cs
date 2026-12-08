using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;

namespace CinemaWebsite.Localization;

public sealed class ValidationMessages : IValidationMetadataProvider
{
    public void CreateValidationMetadata(ValidationMetadataProviderContext context)
    {
        foreach (var attribute in context.ValidationMetadata.ValidatorMetadata.OfType<ValidationAttribute>())
        {
            if (attribute.ErrorMessage != null || attribute.ErrorMessageResourceType != null)
                continue;

            attribute.ErrorMessage = attribute switch
            {
                RequiredAttribute => "The {0} field is required.",
                EmailAddressAttribute => "The {0} field is not a valid email address.",
                PhoneAttribute => "The {0} field is not a valid phone number.",
                StringLengthAttribute => "The field {0} must be a string with a maximum length of {1}.",
                RangeAttribute => "The field {0} must be between {1} and {2}.",
                _ => null
            };
        }
    }
}
