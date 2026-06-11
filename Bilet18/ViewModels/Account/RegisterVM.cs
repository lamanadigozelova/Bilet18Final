using System.ComponentModel.DataAnnotations;

namespace Bilet18.ViewModels.Account
{
    public class RegisterVM
    {
        [Required(ErrorMessage = "Email is required")]
        [MinLength(2, ErrorMessage = "Email qisadir")]
        [MaxLength(50, ErrorMessage = "Email uzundur")]
        public string Name { get; set; }


        [Required(ErrorMessage = "Email is required")]
        [MinLength(2, ErrorMessage = "Email qisadir")]
        [MaxLength(50, ErrorMessage = "Email uzundur")]
        public string Surname { get; set; }
        [Required(ErrorMessage = "Email is required")]
        [MinLength(2, ErrorMessage = "Email qisadir")]
        [MaxLength(50, ErrorMessage = "Email uzundur")]

        public string Username { get; set; }
        [Required(ErrorMessage = "Email is required")]
        [MinLength(2, ErrorMessage = "Email qisadir")]
        [MaxLength(50, ErrorMessage = "Email uzundur")]
        [DataType(DataType.Password)]

        public string Password { get; set; }
        [Required(ErrorMessage = "Email is required")]
        [MinLength(2, ErrorMessage = "Email qisadir")]
        [MaxLength(50, ErrorMessage = "Email uzundur")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        [Required(ErrorMessage = "Teleb olunur")]
        [Compare(nameof(Password))]
        public string ConfirmPassword { get; set; }




    }
}
