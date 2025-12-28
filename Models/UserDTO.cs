using System.ComponentModel.DataAnnotations;
using UserCrudApi.Validators;

namespace UserCrudApi.Models
{
    public class UserDTO
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "name is required")]
        [StringLength(100)]
        public string Name { get; set; }
        [EmailAddress(ErrorMessage = "enter valid email address")]
        public string Email { get; set; }
        [Required(ErrorMessage = "address is required")]
        public string Address { get; set; }
        //[DateCheck]
        //public DateTime CreationDate { get; set; }

        //[Range(18, 100)]
        //public int Age { get; set; }

        //public string Password { get; set; }
        //[Compare(nameof(Password))]
        //public string ConfirmPassword { get; set; }
    }
}
