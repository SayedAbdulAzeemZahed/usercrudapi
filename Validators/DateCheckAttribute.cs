using System.ComponentModel.DataAnnotations;

namespace UserCrudApi.Validators
{
    public class DateCheckAttribute:ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value , ValidationContext validationContext)
        {
           var date = (DateTime?)value;
            if(date <DateTime.Now)
            {
                return new ValidationResult("The date must be greater then or equal to todays date");
            }
            return ValidationResult.Success;
        }
    }
}
