using System.ComponentModel.DataAnnotations;

namespace Bilet18.ViewModels.Account
{
    public class LoginVM
    {
        [Required(ErrorMessage = "Bu alan zorunludur.")]
        public string UserNameOrEmail { get; set; }
        [Required(ErrorMessage = "Bu alan zorunludur.")]
        public string Password { get; set; }
        [Required(ErrorMessage = "Bu alan zorunludur.")]
        public bool RememberMe { get; set; }
    }
}
